"""Trusted coordinator operations; fixture execution lives in worker.py."""
import argparse
from contextlib import closing
from datetime import datetime, timezone
import json
import os
from pathlib import Path
import subprocess
import sys
from .client import bytea, canonical, fixture_environment, identity, sha
from .inventory import normalize_fixture, register, registration_records, registrations, REPO
from .. import nativeRegistrations
from .importer import provenance, start_run
from .diagnostics import stage

sys.path.insert(0, str(REPO/'scripts/test262'))
import catalog
import nativePorting


def git(*arguments):
    return subprocess.check_output(['git','-C',str(REPO),*arguments],text=True).strip()


def github_validation(repository, revision):
    # gh credential is scoped to trusted coordinator; not fixture environment.
    result = json.loads(subprocess.check_output(['gh','api',f'repos/{repository}/actions/workflows/test262-mvp.yml/runs?head_sha={revision}&per_page=100'],text=True))
    valid = [r for r in result['workflow_runs'] if r['head_sha']==revision and r['head_branch']=='master'
             and r['event']=='push' and r['conclusion']=='success' and r['status']=='completed']
    if not valid:
        raise ValueError('No successful master-push Test262 MVP validation for exact target SHA')
    run = max(valid,key=lambda r:r['id'])
    # The server response is evidence. Restrict to known fields; never execute retrieved text.
    return {key:run[key] for key in ('id','head_sha','head_branch','event','conclusion','html_url','workflow_id','updated_at')}


def fixture_eligibility(kind, original, row, capabilities):
    state = 'runnable'
    reasons = [reason['code'] for reason in original['reasons']]
    if row['is_support_file']:
        state = 'policy-excluded'
    elif kind == 'native' and not nativePorting.porting_supported_path(row['path']):
        state = 'policy-excluded'
        reasons.append('native-porting-area')
    elif row['metadata_state'] != 'valid':
        state = 'metadata-error'
    elif kind == 'mvp-composite' and original['state'] != 'runnable':
        state = 'harness-gap'
    elif kind == 'native':
        if not nativePorting.native_eligible_state(dict(original, reasons=canonical(original['reasons']))):
            state = 'harness-gap'
        meta = row['metadata']
        negative = meta.get('negative') or {}
        if (negative.get('phase') in ('parse', 'early', 'resolution')
                or 'raw' in meta.get('flags', [])
                or any(name not in capabilities.get('includes', []) for name in meta.get('includes', []))
                or row['dependency_manifest_digest'] is None):
            state = 'harness-gap'
    return state, reasons


def prepare_inventory(client, args):
    root = Path(args.root).resolve()
    source = git('rev-parse','HEAD')
    if source != args.revision or git('status','--porcelain','--untracked-files=no'):
        raise ValueError('Prepare requires a clean checkout of the requested exact revision')
    with stage('prepare.inventory'):
        inventory = catalog.bridge({'command':'inventory','root':str(root)})
        pin = json.loads((REPO/'tests/test262/test262.pin.json').read_text())['upstream']
        normalized = [normalize_fixture(row,root) for row in inventory]
        tree = nativeRegistrations.pinned_tree(root, pin['commit'])
        native, errors = nativeRegistrations.inventory(REPO / nativeRegistrations.NATIVE_ROOT, tree,
                                                       nativeRegistrations.load_exceptions(REPO))
        if errors:
            raise ValueError('\n'.join(errors))
    with stage('prepare.corpus'):
        corpus, ids = register(client,args.repository,pin,normalized,reuse_sealed=True)
    with stage('prepare.registrations'):
        records = registration_records(native, root, tree, corpus, ids, {row['path']: row['sha256'] for row in normalized})
        snapshot = registrations(client,args.repository,source,records)
    from .execution_identity import execution_identity
    doc=execution_identity(args,corpus,bundled=bool(getattr(args,'managed_worker',None)))
    capabilities=doc['capabilities']
    pid = provenance(client,args.repository,corpus,args.kind,doc)
    eligibility=[]
    for original, row in zip(inventory,normalized):
        state, reasons = fixture_eligibility(args.kind, original, row, capabilities)
        eligibility.append({'repository_id':args.repository,'provenance_id':pid,'fixture_id':ids[row['path']],
                            'eligibility':state,'reason_codes':reasons,
                            'diagnostic':{'source_state':original['state']}})
    client.put('provenance_fixture_eligibility',eligibility)
    return {'source':source, 'corpus':corpus, 'ids':ids, 'snapshot':snapshot,
            'pid':pid, 'doc':doc, 'normalized':normalized, 'eligibility':eligibility}


def current_master(repository):
    result=json.loads(subprocess.check_output(['gh','api',f'repos/{repository}/branches/master'],text=True))
    return result['commit']['sha']


def refresh(client, args):
    """Refresh registration/provenance only. Never allocate screening or publication work."""
    if client.contract['deployment_state']!='active':
        raise ValueError('Registration refresh requires active central authority')
    source=git('rev-parse','HEAD')
    if source!=args.revision or git('status','--porcelain','--untracked-files=no'):
        raise ValueError('Refresh requires a clean checkout of the requested exact revision')
    result={'revision':source, 'screening_started':False, 'publication_started':False}
    def finish(status, **values):
        result.update(status=status, **values)
        Path(args.output).parent.mkdir(parents=True,exist_ok=True)
        Path(args.output).write_text(canonical(result)+'\n')
        return result
    if current_master(args.repository_name)!=source:
        return finish('superseded')
    proof=github_validation(args.repository_name,source)
    old=client.one('reporting_targets',channel='master',evidence_kind='native')
    if old:
        snapshot=client.one('registration_snapshots',snapshot_id=old['registration_snapshot_id'])
        validation=client.one('validation_events',validation_id=old['validation_id']) if old.get('validation_id') else None
        if (snapshot and snapshot['source_revision']==source and snapshot['state']=='sealed'
            and validation and validation['target_revision']==source and validation['conclusion']=='success'):
            return finish('already-current',registration_snapshot=old['registration_snapshot_id'],
                          validation=old['validation_id'],provenance=old['provenance_id'])
    args.kind='native'
    prepared=prepare_inventory(client,args)
    validation=identity(args.repository,'test262-mvp.yml',proof['id'])
    client.put('validation_events',[{'validation_id':validation,'repository_id':args.repository,
        'workflow_identity':'test262-mvp.yml','external_run_key':str(proof['id']),
        'target_revision':source,'conclusion':'success','proof':proof}])
    # A newer push can arrive during inventory registration. Its target must never
    # be overwritten by this now obsolete revision. Immutable preparation is safe.
    if current_master(args.repository_name)!=source:
        return finish('superseded')
    target={'repository_id':args.repository,'channel':'master','evidence_kind':'native',
            'provenance_id':prepared['pid'],'registration_snapshot_id':prepared['snapshot'],
            'validation_id':validation}
    if old:
        client.call('transition','reporting_targets',
                    {k:target[k] for k in ('repository_id','channel','evidence_kind')},old['version'],
                    {k:target[k] for k in ('provenance_id','registration_snapshot_id','validation_id')})
    else:
        client.put('reporting_targets',[target])
    return finish('refreshed',registration_snapshot=prepared['snapshot'],provenance=prepared['pid'],
                  validation=validation,validation_run=proof['id'],validation_url=proof['html_url'])


def prepare(client, args):
    if getattr(args, 'managed_worker', None):
        from .collection import prepared_context
        existing = prepared_context(client, args)
        if existing is not None:
            return existing
    elif (client.contract.get('managed_actions_collection_version') == 1
          and args.budget_key.startswith('actions:')):
        parent = identity(args.repository, args.producer, args.budget_key + ':1')
        if client.call('collection', parent):
            raise ValueError('A managed allocation cannot resume through the legacy supervisor')
    prepared=prepare_inventory(client,args)
    return prepare_from_inventory(client,args,prepared)


def prepare_from_inventory(client, args, prepared, *, recovery_drill=None):
    """Plan against one verified inventory; also used by the bounded disposable drill."""
    source,corpus,ids,snapshot,pid,doc,normalized,eligibility=(prepared[k] for k in
        ('source','corpus','ids','snapshot','pid','doc','normalized','eligibility'))
    if recovery_drill is not None:
        if (args.kind != 'native' or args.candidate_limit != 1 or args.accepted_limit != 1
                or args.attempt_limit != 1 or len(normalized) != 1
                or recovery_drill.get('campaign') != 'live-recovery-2340-two-variants-20261027'
                or type(recovery_drill.get('cursor_before')) is not int
                or recovery_drill['cursor_before'] not in (0, 1)
                or ids[normalized[0]['path']] != recovery_drill.get('fixture_id')
                or sorted(v['variant'] for v in normalized[0]['variants']) != ['non-strict', 'strict']
                or not all(v['required'] for v in normalized[0]['variants'])):
            raise ValueError('Live recovery drill requires the fixed single-fixture bounded plan')
    run = start_run(client,args,pid,args.run_key,source,'mvp' if args.kind=='mvp-composite' else 'native')
    budget = identity(args.repository,'budget',args.budget_key)
    client.put('budget_scopes',[{'budget_scope_id':budget,'repository_id':args.repository,'scope_kind':'run','external_key':args.budget_key,
                                 'candidate_limit':args.candidate_limit,'accepted_limit':args.accepted_limit,
                                 'attempt_limit':args.attempt_limit,'time_limit_ms':args.budget_ms}])
    registered={r['upstream_path'] for r in client.read('registrations',{'snapshot_id':snapshot})}
    eligible={e['fixture_id'] for e in eligibility if e['eligibility']=='runnable'}
    choices=[r for r in normalized if ids[r['path']] in eligible and (args.kind!='native' or r['path'] not in registered) and (not args.area or r['path'].startswith('test/'+args.area+'/'))]
    previous=list(client.read('work_items',{'provenance_id':pid}))
    terminal={(w['fixture_id'],w['variant']) for w in previous if w['state'] in ('completed','deferred','cancelled')}
    unfinished={w['fixture_id'] for w in previous if w['state'] in ('pending','leased')}
    reconciliation=({'fallback_cursor': recovery_drill['cursor_before'],
                     'last_reconciled_revision': source} if recovery_drill is not None else
                    client.one('reconciliation_state',pipeline='native',channel='master') if args.kind=='native' else None)
    choices=[r for r in choices if any((ids[r['path']],v['variant']) not in terminal for v in r['variants'])]
    # Preserve component-sensitive retry hints and a bounded rotating discovery share.
    balanced=[r for r,_ in catalog.area_balanced([(dict(r,path=r['path']),None) for r in choices])]
    resumed=[]
    if args.kind=='native':
        # A rotating discovery cursor must not strand variants from an exhausted
        # allocation. Recovery uses the same provenance/work IDs, never a reset.
        backlog=[r for r in balanced if ids[r['path']] in unfinished]
        balanced=[r for r in balanced if ids[r['path']] not in unfinished]
        discovery_slots=(min(len(balanced),max(1,args.candidate_limit//5))
                         if backlog and args.candidate_limit>1 else 0)
        resumed=backlog[:args.candidate_limit-discovery_slots]
        available=args.candidate_limit-len(resumed)
        cur_hint=reconciliation or {}
        prior=cur_hint.get('last_reconciled_revision') or source
        if prior!=source and subprocess.run(['git','-C',str(REPO),'merge-base','--is-ancestor',prior,source],capture_output=True).returncode:
            raise ValueError('Prior validated target is not an ancestor')
        components=set(nativePorting.classify_changed_components(git('diff','--name-only',prior,source).splitlines()))
        fixtures_by_id={}
        eligible_runs=({r['run_id'] for r in client.read('runs') if r['trust_class'] in ('trusted','legacy')}
                       if recovery_drill is None else set())
        failure_hints=set()
        for observed in (client.read('observations',{'outcome':'fail'}) if recovery_drill is None else ()):
            if observed['run_id'] not in eligible_runs or observed['provenance_id']==pid:
                continue
            if observed['fixture_id'] not in fixtures_by_id:
                fixtures_by_id[observed['fixture_id']]=client.one('fixtures',fixture_id=observed['fixture_id'])
            original_fixture=fixtures_by_id[observed['fixture_id']]
            if components.intersection(nativePorting.candidate_components(original_fixture['upstream_path'])):
                failure_hints.add((original_fixture['upstream_path'],original_fixture['content_sha256'][2:]))
        retries=[r for r in balanced if (r['path'],r['sha256']) in failure_hints]
        fallback=[r for r in balanced if r not in retries]
        cursor=cur_hint.get('fallback_cursor',0)
        if fallback:
            offset=cursor%len(fallback); fallback=fallback[offset:]+fallback[:offset]
        reserve=min(available,max(1,args.candidate_limit//5))
        choices=retries[:available-reserve]+fallback[:max(reserve,available-len(retries[:available-reserve]))]
        if len(choices)<available:
            choices+=retries[available-reserve:available-reserve+(available-len(choices))]
        choices=resumed+choices
    else:
        choices=balanced[:args.candidate_limit]
    work_rows=[{'work_item_id':identity(args.repository,pid,ids[r['path']],v['variant'],0),'repository_id':args.repository,
               'provenance_id':pid,'fixture_id':ids[r['path']],'variant':v['variant'],'retry_generation':0,
               'coherent_area':nativePorting.coherent_area(r['path']),'priority':0,
               'attempt_limit':1 if recovery_drill is not None else 3,
               'selection_reason':{'reason':'fresh provenance discovery'}} for r in choices for v in r['variants']
               if (ids[r['path']],v['variant']) not in terminal]
    discovery_count=len(choices)-len(resumed)
    validation=None
    if args.kind=='native':
        proof=github_validation(args.repository_name,source)
        validation=identity(args.repository,'test262-mvp.yml',proof['id'])
        client.put('validation_events',[{'validation_id':validation,'repository_id':args.repository,'workflow_identity':'test262-mvp.yml',
                                          'external_run_key':str(proof['id']),'target_revision':source,'conclusion':'success','proof':proof}])
    if args.kind=='native' and current_master(args.repository_name)!=source:
        raise ValueError('Master advanced during preparation; rerun at the current revision')
    target={'repository_id':args.repository,'channel':'master','evidence_kind':args.kind,'provenance_id':pid,
            'registration_snapshot_id':snapshot,'validation_id':validation}
    if recovery_drill is None:
        old=client.one('reporting_targets',channel='master',evidence_kind=args.kind)
        if old:
            client.call('transition','reporting_targets',{k:target[k] for k in ('repository_id','channel','evidence_kind')},old['version'],
                        {k:target[k] for k in ('provenance_id','registration_snapshot_id','validation_id')})
        else:
            client.put('reporting_targets',[target])
    cur=reconciliation
    rec_record = None
    if args.kind=='native' and recovery_drill is None:
        if cur is None:
            cur={'repository_id':args.repository,'pipeline':'native','channel':'master','authority_epoch':client.epoch,'version':0,'fallback_cursor':0}
            client.put('reconciliation_state',[cur])
        base=cur.get('last_reconciled_revision') or source
        if base!=source and subprocess.run(['git','-C',str(REPO),'merge-base','--is-ancestor',base,source],capture_output=True).returncode:
            raise ValueError('Previous target is not an ancestor; explicit audited authority reset required')
        # Independent recovery at the same SHA gets a new run key/plan, even with an unchanged cursor.
        rec=identity(args.repository,'reconcile',args.run_key)
        rec_record = {'reconciliation_id':rec,'repository_id':args.repository,'pipeline':'native','channel':'master',
                      'validation_id':validation,'base_revision':base,'attribution':'validated-range',
                      'components':nativePorting.classify_changed_components(git('diff','--name-only',base,source).splitlines()),
                      'plan_sha256':bytea(sha({'work':work_rows,'next_cursor':cur['fallback_cursor']+discovery_count})),
                      'expected_cursor_version':cur['version']}
    result={'repository':args.repository,'producer':args.producer,'run':run,'budget':budget,'provenance':pid,
            'kind':args.kind,'revision':source,'registration_snapshot':snapshot,'validation':validation,
            'corpus':corpus,'candidate_ids':[ids[r['path']] for r in choices],'cap_ms':args.cap_ms,'identity':doc}
    result['compilation_coverage'] = getattr(args, 'compilation_coverage', False)
    if recovery_drill is not None:
        result['planning_scope'] = dict(recovery_drill, shared_cursor_changed=False,
                                        reporting_target_changed=False)
    result['recovery']={'resumed_fixtures':len(resumed),'discovery_fixtures':discovery_count,
                        'queued_variants':len(work_rows),
                        'reused_terminal_variants':sum((ids[r['path']],v['variant']) in terminal for r in choices for v in r['variants']),
                        'cursor_before':cur['fallback_cursor'] if args.kind=='native' else None,
                        'cursor_after':cur['fallback_cursor']+discovery_count if args.kind=='native' else None}
    if getattr(args, 'managed_worker', None):
        from .collection import register_plan
        return register_plan(client, args, result, work_rows, rec_record)
    if rec_record is not None:
        client.put('reconciliations',[rec_record])
        client.call('reconcile',rec_record['reconciliation_id'],cur['version'],cur['fallback_cursor']+discovery_count,work_rows)
    else:
        client.put('work_items',work_rows)
    client.put('budget_work_items',[{'repository_id':args.repository,'budget_scope_id':budget,'work_item_id':w['work_item_id']} for w in work_rows])
    Path(args.output).parent.mkdir(parents=True,exist_ok=True)
    Path(args.output).write_text(canonical(result)+'\n')
    return {key:value for key,value in result.items() if key!='identity'}


def seal(client,args):
    context=json.loads(Path(args.context).read_text())
    if context['kind']!='native':
        raise ValueError('Native batch needs native context')
    managed = context.get('managed_version') == 1
    if managed:
        from .collection import check_seal
        check_seal(client, args, context)
    with client.view():
        trusted={r['run_id']: r for r in client.read('runs',{'provenance_id':context['provenance']}) if r['trust_class']=='trusted'}
        budget=client.one('budget_scopes',budget_scope_id=context['budget'])
        accepted=[]; bindings=[]
        for fid in context['candidate_ids']:
            # Older pending contexts may predate native porting area exclusions.
            fixture = client.one('fixtures', fixture_id=fid)
            if not nativePorting.porting_supported_path(fixture['upstream_path']):
                continue
            by_variant={}; contradicted=False
            for o in client.read('observations',{'provenance_id':context['provenance'],'fixture_id':fid}):
                if o['run_id'] not in trusted or client.one('observation_invalidations',observation_id=o['observation_id']):
                    continue
                # Only product evidence contradicts; infrastructure errors/incomplete attempts are retryable.
                if o['outcome'] in ('fail','unsupported'):
                    contradicted=True
                elif o['outcome']=='pass' and o['source_kind']=='live':
                    diagnostics = trusted[o['run_id']].get('environment_diagnostics') or {}
                    if diagnostics.get('managed_collection_run_id'):
                        if not o.get('work_item_id'):
                            continue
                        item = client.one('work_items', work_item_id=o['work_item_id'])
                        if (item is None or item['completion_observation_id'] != o['observation_id']
                                or item['lease_generation'] != o['lease_generation']):
                            continue
                    by_variant.setdefault(o['variant'],[]).append(o)
            required=[v['variant'] for v in client.read('fixture_variants',{'fixture_id':fid}) if v['required']]
            if contradicted or not required or any(not by_variant.get(v) for v in required):
                continue
            accepted.append(fid)
            for v in required:
                chosen=max(by_variant[v],key=lambda o:(o['received_at'],o['observation_id']))
                bindings.append({'fixture_id':fid,'variant':v,'observation_id':chosen['observation_id']})
            if len(accepted)>=budget['accepted_limit']:
                break
    if not accepted:
        return {'accepted':0,'batch':None}
    batch=identity(args.repository,'native-batch',args.batch_key)
    if managed:
        existing = client.one('native_batches', batch_id=batch)
        if existing and existing['state'] == 'sealed':
            result = {'batch':batch,'accepted':len(client.rows('batch_fixtures',batch_id=batch,state='accepted')),
                      'context':context}
            Path(args.output).write_text(canonical(result)+'\n')
            return result
    client.put('native_batches',[{'batch_id':batch,'repository_id':args.repository,'batch_key':args.batch_key,'provenance_id':context['provenance'],
                                  'validation_id':context['validation'],'registration_snapshot_id':context['registration_snapshot'],'budget_scope_id':context['budget']}])
    client.put('batch_fixtures',[{'batch_id':batch,'fixture_id':f,'state':'accepted'} for f in accepted])
    client.put('batch_evidence',[dict(row,batch_id=batch) for row in bindings])
    stored=client.one('native_batches',batch_id=batch)
    client.call('transition','native_batches',{'batch_id':batch},stored['version'] if stored else 0,{'state':'sealed'})
    result={'batch':batch,'accepted':len(accepted),'context':context}
    Path(args.output).write_text(canonical(result)+'\n')
    return result


def generate(client,args):
    """Build a disposable nativePorting cache solely from central sealed evidence."""
    batch=json.loads(Path(args.batch_file).read_text())
    context=batch['context']; batch_id=batch['batch']
    with client.view():
        return generate_from_view(client,args,context,batch_id)


def generate_from_view(client,args,context,batch_id):
    stored=client.one('native_batches',batch_id=batch_id)
    if stored is None or stored['state']!='sealed' or context['revision']!=git('rev-parse','HEAD'):
        raise ValueError('Generation needs fresh sealed acceptance at the current checkout SHA')
    fixtures = [client.one('fixtures', fixture_id=member['fixture_id'])
                for member in client.read('batch_fixtures',{'batch_id':batch_id,'state':'accepted'})]
    for fixture in fixtures:
        if not nativePorting.porting_supported_path(fixture['upstream_path']):
            # Never silently trim an already sealed batch or partially generate it.
            raise ValueError('Sealed fixture is outside supported areas: ' + fixture['upstream_path'])
    cache=Path(args.cache)
    if cache.exists():
        raise ValueError('Generation cache must be new; never restore downstream authority')
    pin=context['identity']['upstream']['commit']
    doc=context['identity']; compiler=sha(doc['binaries']); harness=sha(doc['harness']); environment=sha(doc['environment_identity'])
    with closing(nativePorting.connect(cache)) as db:
        nativePorting.create_run(db,argparse.Namespace(run_id=context['run'],batch_id=batch_id,trigger_revision=context['revision'],base_revision=context['revision'],pin=pin,
                                  candidate_limit=500,accepted_limit=500,variant_limit=2000,time_limit=86400))
        db.execute('INSERT INTO active_provenance VALUES(?,?,?,?,0)',(context['run'],compiler,harness,environment))
        for f in fixtures:
            evidence=list(client.read('batch_evidence',{'batch_id':batch_id,'fixture_id':f['fixture_id']}))
            db.execute('INSERT INTO candidates VALUES(?,?,?,?,?,?,?,?,?,0)',(context['run'],f['upstream_path'],f['content_sha256'][2:],canonical(sorted(e['variant'] for e in evidence)),
                       'central sealed evidence','native',context['provenance'],sha(doc['capabilities']),'accepted'))
            for e in evidence:
                o=client.one('observations',observation_id=e['observation_id'])
                db.execute('''INSERT INTO attempts(run_id,path,variant,fixture_sha256,pin,compiler_identity,harness_identity,environment_identity,phase,diagnostic,outcome,failure_class,started_at,finished_at) VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?,?)''',
                           (context['run'],f['upstream_path'],e['variant'],f['content_sha256'][2:],pin,compiler,harness,environment,o['phase'],o['diagnostic_summary'],o['outcome'],o['failure_class'],datetime.fromisoformat(o['started_at']).timestamp(),datetime.fromisoformat(o['finished_at']).timestamp()))
        db.commit()
        return nativePorting.generate_batch(db,argparse.Namespace(run_id=context['run'],upstream=args.root,destination=str(REPO),output=args.output))

