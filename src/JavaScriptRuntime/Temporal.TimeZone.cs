using System.Globalization;
using System.Numerics;

namespace JavaScriptRuntime;

public static partial class Temporal
{
    private static readonly Lazy<Dictionary<string, TimeZoneInfo>> HostTimeZones = new(() =>
        TimeZoneInfo.GetSystemTimeZones().Where(zone => zone.HasIanaId)
            .ToDictionary(zone => zone.Id, StringComparer.OrdinalIgnoreCase));

    private static readonly HashSet<string> UtcZoneIdentifiers = new(StringComparer.OrdinalIgnoreCase)
    {
        "UTC", "Etc/UTC", "GMT", "Etc/GMT", "GMT+0", "Etc/GMT+0", "GMT-0", "Etc/GMT-0", "GMT0", "Etc/GMT0",
        "Greenwich", "Etc/Greenwich", "UCT", "Etc/UCT", "Universal", "Etc/Universal", "Zulu", "Etc/Zulu"
    };

    internal sealed class Zone
    {
        internal static readonly Zone Utc = new("UTC", 0);

        private readonly TimeZoneInfo? _rules;
        private readonly long _fixedOffset;
        private readonly long[] _possibleOffsets = [];

        internal Zone(string identifier, int offsetMinutes)
        {
            Identifier = identifier;
            _fixedOffset = offsetMinutes * TimeUnitLength(TimeUnit.Minute);
        }

        internal Zone(TimeZoneInfo rules)
        {
            Identifier = rules.Id;
            _rules = rules;
            var offsets = new HashSet<long> { rules.BaseUtcOffset.Ticks * 100 };
            foreach (var rule in rules.GetAdjustmentRules())
            {
                var standard = rules.BaseUtcOffset + rule.BaseUtcOffsetDelta;
                offsets.Add(standard.Ticks * 100);
                offsets.Add((standard + rule.DaylightDelta).Ticks * 100);
            }
            _possibleOffsets = [.. offsets];
        }

        internal string Identifier { get; }
        internal bool IsNamed => _rules is not null;
        internal bool CanChangeOffset => _possibleOffsets.Length > 1;

        internal long OffsetAt(BigInteger epoch)
            => _rules is null ? _fixedOffset : TryGetHostUtc(epoch) is DateTime utc
                ? _rules.GetUtcOffset(utc).Ticks * 100
                : throw new RangeError("Temporal named time zones require an instant within the host time-zone range");

        private static DateTime? TryGetHostUtc(BigInteger epoch)
        {
            var ticks = FloorDivide(epoch, 100) + DateTime.UnixEpoch.Ticks;
            return ticks < DateTime.MinValue.Ticks || ticks > DateTime.MaxValue.Ticks
                ? null : new DateTime((long)ticks, DateTimeKind.Utc);
        }

        private List<BigInteger> PossibleInstants(BigInteger local)
        {
            var candidates = new List<BigInteger>(2);
            foreach (var offset in _possibleOffsets)
            {
                var epoch = local - offset;
                if (TryGetHostUtc(epoch) is DateTime utc && _rules!.GetUtcOffset(utc).Ticks * 100 == offset)
                {
                    candidates.Add(epoch);
                }
            }
            candidates.Sort();
            return candidates;
        }

        internal BigInteger ResolveLocal(BigInteger local, string disambiguation = "compatible",
            long? offset = null, string offsetMode = "reject", bool matchMinutes = false)
        {
            if (offset.HasValue)
            {
                if (offsetMode == "use")
                {
                    return local - offset.Value;
                }
                // Offset matching interprets the wall-clock ISO date as UTC first.
                if (offsetMode != "ignore" && BigInteger.Abs(FloorDivide(local, NanosecondsPerDay)) > 100_000_000)
                {
                    throw new RangeError("Temporal wall-clock date is outside the instant day range");
                }
            }
            if (_rules is null)
            {
                if (offsetMode == "reject" && offset.HasValue && offset != _fixedOffset)
                {
                    throw new RangeError("Offset does not match the Temporal time zone");
                }
                return local - _fixedOffset;
            }

            var candidates = PossibleInstants(local);
            if (offset.HasValue && offsetMode != "ignore")
            {
                foreach (var candidate in candidates)
                {
                    var exact = (long)(local - candidate);
                    if (exact == offset || matchMinutes && RoundOffsetToMinute(exact) == offset)
                    {
                        return candidate;
                    }
                }
                if (offsetMode == "reject")
                {
                    throw new RangeError("Offset does not match the Temporal time zone");
                }
            }
            if (candidates.Count == 1)
            {
                return candidates[0];
            }
            if (disambiguation == "reject")
            {
                throw new RangeError("Temporal local time is ambiguous or does not exist in this time zone");
            }
            if (candidates.Count != 0)
            {
                return disambiguation == "later" ? candidates[^1] : candidates[0];
            }

            // Interpret skipped wall time using the opposite side's offset. This
            // also handles changes other than one hour, including skipped dates.
            var before = OffsetAt(local - NanosecondsPerDay);
            var after = OffsetAt(local + NanosecondsPerDay);
            if (after <= before)
            {
                throw new RangeError("The host time zone could not resolve the Temporal local time");
            }
            return local - (disambiguation == "earlier" ? after : before);
        }

        internal BigInteger StartOfDay(long days)
        {
            var local = new BigInteger(days) * NanosecondsPerDay;
            if (_rules is null)
            {
                return local - _fixedOffset;
            }
            var candidates = PossibleInstants(local);
            if (candidates.Count != 0)
            {
                return candidates[0];
            }
            var before = ResolveLocal(local, "earlier");
            var after = ResolveLocal(local, "later");
            var oldOffset = OffsetAt(before);
            // Midnight is in a gap. Find its transition, not midnight shifted
            // by the whole gap (the gap may have started on the previous date).
            while (after - before > 1)
            {
                var mid = before + (after - before) / 2;
                if (OffsetAt(mid) == oldOffset)
                {
                    before = mid;
                }
                else
                {
                    after = mid;
                }
            }
            return after;
        }
    }

    private static Zone ParseTimeZoneIdentifier(string text)
    {
        if (UtcZoneIdentifiers.Contains(text))
        {
            return Zone.Utc;
        }
        if (text.Length != 0 && text[0] is '+' or '-')
        {
            var minutes = ParseInstantTimeZoneOffsetMinutes(text);
            return new Zone(FormatOffsetTimeZoneIdentifier(minutes), minutes);
        }
        return FindNamedTimeZone(text) ?? throw new RangeError("Unknown Temporal time-zone identifier");
    }

    private static Zone? FindNamedTimeZone(string text)
    {
        if (UtcZoneIdentifiers.Contains(text))
        {
            return Zone.Utc;
        }
        if (text.Contains('=') || !AnnotationPattern().IsMatch(text)
            || text.Split('/').Any(part => part is "." or "..")
            || text.StartsWith("right/", StringComparison.OrdinalIgnoreCase)
            || text.StartsWith("posix/", StringComparison.OrdinalIgnoreCase)
            || text.Equals("localtime", StringComparison.OrdinalIgnoreCase)
            || text.Equals("posixrules", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }
        if (TimeZoneInfo.TryFindSystemTimeZoneById(text, out var zone) && zone.HasIanaId
            || HostTimeZones.Value.TryGetValue(text, out zone))
        {
            return new Zone(zone);
        }
        return null;
    }

    private static long RoundOffsetToMinute(long offset)
        => (long)RoundTimeDuration(offset, TimeUnitLength(TimeUnit.Minute), TemporalRoundingMode.HalfExpand);

    private static string FormatOffsetNanoseconds(long offset, bool minutePrecision = false)
    {
        if (minutePrecision)
        {
            offset = RoundOffsetToMinute(offset);
        }
        var minutes = System.Math.Abs(offset) / TimeUnitLength(TimeUnit.Minute);
        var sign = offset < 0 ? "-" : "+";
        var result = sign + (minutes / 60).ToString("D2", CultureInfo.InvariantCulture)
            + ":" + (minutes % 60).ToString("D2", CultureInfo.InvariantCulture);
        var remainder = System.Math.Abs(offset) % TimeUnitLength(TimeUnit.Minute);
        return remainder == 0 ? result : result + ":" + (remainder / TimeUnitLength(TimeUnit.Second))
            .ToString("D2", CultureInfo.InvariantCulture);
    }
}
