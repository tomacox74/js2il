using System.Threading.Tasks;

namespace Jroc.Tests.Function
{
    public class ExecutionTests : ExecutionTestsBase
    {
        public ExecutionTests() : base("Function")
        {
        }

        [Fact]
        public Task Function_DefaultParameterExpression() { var testName = nameof(Function_DefaultParameterExpression); return ExecutionTest(testName); }

        [Fact]
        public Task Function_DefaultParameterValue() { var testName = nameof(Function_DefaultParameterValue); return ExecutionTest(testName); }

        [Fact]
        public Task Function_GlobalFunctionCallsGlobalFunction() { var testName = nameof(Function_GlobalFunctionCallsGlobalFunction); return ExecutionTest(testName); }

        [Fact]
        public Task Function_GlobalFunctionChangesGlobalVariableValue() { var testName = nameof(Function_GlobalFunctionChangesGlobalVariableValue); return ExecutionTest(testName); }

        [Fact]
        public Task Function_GlobalFunctionDeclaresAndCallsNestedFunction() { var testName = nameof(Function_GlobalFunctionDeclaresAndCallsNestedFunction); return ExecutionTest(testName); }

        [Fact]
        public Task Function_GlobalFunctionLogsGlobalVariable() { var testName = nameof(Function_GlobalFunctionLogsGlobalVariable); return ExecutionTest(testName); }

        [Fact]
        public Task Function_GlobalFunctionReturnsNestedFunction_LogsParamAndGlobal() { var testName = nameof(Function_GlobalFunctionReturnsNestedFunction_LogsParamAndGlobal); return ExecutionTest(testName); }

        [Fact]
        public Task Function_GlobalFunctionWithArrayIteration() { var testName = nameof(Function_GlobalFunctionWithArrayIteration); return ExecutionTest(testName); }

        [Fact]
        public Task Function_GlobalFunctionWithMultipleParameters() { var testName = nameof(Function_GlobalFunctionWithMultipleParameters); return ExecutionTest(testName); }

        [Fact]
        public Task Function_GlobalFunctionWithParameter() { var testName = nameof(Function_GlobalFunctionWithParameter); return ExecutionTest(testName); }

        [Fact]
        public void Function_BitwiseInitializerReadsRedeclaredParameter()
        {
            var result = InMemoryTestCompiler.CompileAndExecute(
                nameof(Function_BitwiseInitializerReadsRedeclaredParameter), "Function", _ => ("""
                "use strict";
                function update(value) {
                    var value = 16 | (value & 7);
                    return value;
                }
                console.log(update(11));
                """, null));
            Assert.Equal($"19{Environment.NewLine}", result.Output);
        }

        [Fact]
        public Task Function_HelloWorld() { var testName = nameof(Function_HelloWorld); return ExecutionTest(testName); }

        [Fact]
        public Task Function_IIFE_Classic() { var testName = nameof(Function_IIFE_Classic); return ExecutionTest(testName); }

        [Fact]
        public Task Function_IIFE_Recursive() { var testName = nameof(Function_IIFE_Recursive); return ExecutionTest(testName); }

        [Fact]
        public Task Function_IsEven_CompareResultToTrue() { var testName = nameof(Function_IsEven_CompareResultToTrue); return ExecutionTest(testName); }

        [Fact]
        public Task Function_NestedFunctionAccessesMultipleScopes() { var testName = nameof(Function_NestedFunctionAccessesMultipleScopes); return ExecutionTest(testName); }

        [Fact]
        public Task Function_NestedFunctionLogsOuterParameter() { var testName = nameof(Function_NestedFunctionLogsOuterParameter); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ParameterDestructuring_Object() { var testName = nameof(Function_ParameterDestructuring_Object); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ReturnsStaticValueAndLogs() { var testName = nameof(Function_ReturnsStaticValueAndLogs); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ReturnObjectWithClosure() { var testName = nameof(Function_ReturnObjectWithClosure); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ClosureEscapesScope_ObjectLiteralProperty() { var testName = nameof(Function_ClosureEscapesScope_ObjectLiteralProperty); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ClosureMutatesOuterVariable() { var testName = nameof(Function_ClosureMutatesOuterVariable); return ExecutionTest(testName); }

        [Fact]
        public Task Function_SchedulerConversionsStableLoads() { var testName = nameof(Function_SchedulerConversionsStableLoads); return ExecutionTest(testName); }

        [Fact]
        public Task Function_SchedulerLiteralArguments() { var testName = nameof(Function_SchedulerLiteralArguments); return ExecutionTest(testName); }

        [Fact]
        public Task Function_SchedulerCallResults() { var testName = nameof(Function_SchedulerCallResults); return ExecutionTest(testName); }

        [Fact]
        public Task Function_SchedulerGeneralRegions() { var testName = nameof(Function_SchedulerGeneralRegions); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Closure_OuterNeedsLeafScopeInstanceToCallInner() { var testName = nameof(Function_Closure_OuterNeedsLeafScopeInstanceToCallInner); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Closure_MultiLevel_ReadWriteAcrossScopes() { var testName = nameof(Function_Closure_MultiLevel_ReadWriteAcrossScopes); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ArrowFunctionExpression_ConciseBody_ForEachCapturesOuter() { var testName = nameof(Function_ArrowFunctionExpression_ConciseBody_ForEachCapturesOuter); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Arguments_Basics() { var testName = nameof(Function_Arguments_Basics); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Arguments_CalleeIdentity() { var testName = nameof(Function_Arguments_CalleeIdentity); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Arguments_NoFalsePositive_ObjectLiteralKey() { var testName = nameof(Function_Arguments_NoFalsePositive_ObjectLiteralKey); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Arguments_ComputedKey_TriggersBinding() { var testName = nameof(Function_Arguments_ComputedKey_TriggersBinding); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Arguments_MappedParameterAliasing() { var testName = nameof(Function_Arguments_MappedParameterAliasing); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Arguments_Length_Delete() { var testName = nameof(Function_Arguments_Length_Delete); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Arguments_Unmapped_StrictAndComplex() { var testName = nameof(Function_Arguments_Unmapped_StrictAndComplex); return ExecutionTest(testName); }

        [Fact]
        public Task Function_FunctionExpression_AsExpression_ArrayMapCapturesOuter() { var testName = nameof(Function_FunctionExpression_AsExpression_ArrayMapCapturesOuter); return ExecutionTest(testName); }

        [Fact]
        public Task Function_CallViaVariable_Reassignment() { var testName = nameof(Function_CallViaVariable_Reassignment); return ExecutionTest(testName); }

        [Fact]
        public Task Function_NestedFunctionExpression_ReturnedAndCalledViaVariable() { var testName = nameof(Function_NestedFunctionExpression_ReturnedAndCalledViaVariable); return ExecutionTest(testName); }

        [Fact]
        public Task Function_NestedFunctionDeclaration_AssignedAndCalledViaVariable() { var testName = nameof(Function_NestedFunctionDeclaration_AssignedAndCalledViaVariable); return ExecutionTest(testName); }

        [Fact]
        public Task Function_CallViaVariable_Reassignment_ClosureValues() { var testName = nameof(Function_CallViaVariable_Reassignment_ClosureValues); return ExecutionTest(testName); }

        [Fact]
        public Task Function_CallViaVariable_Arity0() { var testName = nameof(Function_CallViaVariable_Arity0); return ExecutionTest(testName); }

        [Fact]
        public Task Function_CallViaVariable_Arity1() { var testName = nameof(Function_CallViaVariable_Arity1); return ExecutionTest(testName); }

        [Fact]
        public Task Function_CallViaVariable_Arity2() { var testName = nameof(Function_CallViaVariable_Arity2); return ExecutionTest(testName); }

        [Fact]
        public Task Function_CallViaVariable_Arity3() { var testName = nameof(Function_CallViaVariable_Arity3); return ExecutionTest(testName); }

        [Fact]
        public Task Function_CallViaVariable_Arity4() { var testName = nameof(Function_CallViaVariable_Arity4); return ExecutionTest(testName); }

        [Fact]
        public Task Function_CommonArityDynamicDispatch() { var testName = nameof(Function_CommonArityDynamicDispatch); return ExecutionTest(testName); }

        [Fact]
        public Task Function_StrictBareCalls_PreserveThisAndDirectFastPath() { var testName = nameof(Function_StrictBareCalls_PreserveThisAndDirectFastPath); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ObjectLiteralMethod_ThisBinding() { var testName = nameof(Function_ObjectLiteralMethod_ThisBinding); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ObjectLiteralMethod_ThisBinding_AsyncAwait() { var testName = nameof(Function_ObjectLiteralMethod_ThisBinding_AsyncAwait); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ObjectLiteralValueFunction_ForEachCapturesOuter() { var testName = nameof(Function_ObjectLiteralValueFunction_ForEachCapturesOuter); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Apply_Basic() { var testName = nameof(Function_Apply_Basic); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Apply_ThisArg() { var testName = nameof(Function_Apply_ThisArg); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Apply_NullArgArray_TreatedAsEmpty() { var testName = nameof(Function_Apply_NullArgArray_TreatedAsEmpty); return ExecutionTest(testName); }

        // Regression: storing a captured boolean into a typed scope field must emit the correct value type.
        [Fact]
        public Task Function_Closure_CapturedBoolean_AssignAndRead() { var testName = nameof(Function_Closure_CapturedBoolean_AssignAndRead); return ExecutionTest(testName); }

        [Fact]
        public Task Function_VariableDeclaration_UndefinedInit_TypedReferenceAssignment() { var testName = nameof(Function_VariableDeclaration_UndefinedInit_TypedReferenceAssignment); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Call_Basic() { var testName = nameof(Function_Call_Basic); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Call_Spread_Basic() { var testName = nameof(Function_Call_Spread_Basic); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Call_Spread_Middle() { var testName = nameof(Function_Call_Spread_Middle); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Call_Spread_Multiple() { var testName = nameof(Function_Call_Spread_Multiple); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Call_Spread_EvaluationOrder() { var testName = nameof(Function_Call_Spread_EvaluationOrder); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Call_Spread_StringIterable() { var testName = nameof(Function_Call_Spread_StringIterable); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Call_Spread_MemberCall_ConsoleLog() { var testName = nameof(Function_Call_Spread_MemberCall_ConsoleLog); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Bind_Basic_PartialApplication() { var testName = nameof(Function_Bind_Basic_PartialApplication); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Bind_ThisBinding_IgnoresCallReceiver() { var testName = nameof(Function_Bind_ThisBinding_IgnoresCallReceiver); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Bind_Metadata_LengthNameAndPrototype() { var testName = nameof(Function_Bind_Metadata_LengthNameAndPrototype); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Bind_Construct_NewTargetAndPrototype() { var testName = nameof(Function_Bind_Construct_NewTargetAndPrototype); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ApplyBind_DominoPushAll() { var testName = nameof(Function_ApplyBind_DominoPushAll); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Prototype_ObjectCreate_ObjectPrototype() { var testName = nameof(Function_Prototype_ObjectCreate_ObjectPrototype); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Prototype_Bind_PropertyExists() { var testName = nameof(Function_Prototype_Bind_PropertyExists); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Prototype_Constructor_ReferencesFunction() { var testName = nameof(Function_Prototype_Constructor_ReferencesFunction); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Prototype_ToString_Basic() { var testName = nameof(Function_Prototype_ToString_Basic); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Instance_Length_Name_Basic() { var testName = nameof(Function_Instance_Length_Name_Basic); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Instance_Length_Name_DescriptorOwnProperties() { var testName = nameof(Function_Instance_Length_Name_DescriptorOwnProperties); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Constructor_New_ConstantString_Basic() { var testName = nameof(Function_Constructor_New_ConstantString_Basic); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Constructor_Call_Length_Name() { var testName = nameof(Function_Constructor_Call_Length_Name); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Constructor_GlobalScope_NoClosure() { var testName = nameof(Function_Constructor_GlobalScope_NoClosure); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Constructor_NonLiteral_RuntimeError() { var testName = nameof(Function_Constructor_NonLiteral_RuntimeError); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Constructor_SyntaxError() { var testName = nameof(Function_Constructor_SyntaxError); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Constructor_New_ShadowedLocal_NoSyntaxError() { var testName = nameof(Function_Constructor_New_ShadowedLocal_NoSyntaxError); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ConstructedInstance_ObjectSemantics() { var testName = nameof(Function_ConstructedInstance_ObjectSemantics); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Instance_Name_DynamicFunctionLineColumnPattern_NoFalseAnonymous() { var testName = nameof(Function_Instance_Name_DynamicFunctionLineColumnPattern_NoFalseAnonymous); return ExecutionTest(testName); }

        [Fact]
        public Task Function_MaxParameters_16() { var testName = nameof(Function_MaxParameters_16); return ExecutionTest(testName); }

        [Fact]
        public Task Function_MaxParameters_32_CallViaVariable() { var testName = nameof(Function_MaxParameters_32_CallViaVariable); return ExecutionTest(testName); }

        [Fact]
        public Task Function_NewExpression_CapturesOuterCtor() { var testName = nameof(Function_NewExpression_CapturesOuterCtor); return ExecutionTest(testName); }

        [Fact]
        public Task Function_NewExpression_MemberCallee_Compiles() { var testName = nameof(Function_NewExpression_MemberCallee_Compiles); return ExecutionTest(testName); }

        [Fact]
        public Task Function_NewTarget_NewVsCall() { var testName = nameof(Function_NewTarget_NewVsCall); return ExecutionTest(testName); }

        [Fact]
        public Task Function_NewTarget_Arrow_Inherits() { var testName = nameof(Function_NewTarget_Arrow_Inherits); return ExecutionTest(testName); }

        [Fact]
        public Task Function_RestParameters_Basic() { var testName = nameof(Function_RestParameters_Basic); return ExecutionTest(testName); }

        [Fact]
        public Task Function_RestParameters_WithNamedParams() { var testName = nameof(Function_RestParameters_WithNamedParams); return ExecutionTest(testName); }

        [Fact]
        public Task Function_RestParameters_Empty() { var testName = nameof(Function_RestParameters_Empty); return ExecutionTest(testName); }

        [Fact]
        public Task Function_RestParameters_MultipleNamed() { var testName = nameof(Function_RestParameters_MultipleNamed); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ParameterTypeInference_EscapedFunction_KeepsObjectSignature() { var testName = nameof(Function_ParameterTypeInference_EscapedFunction_KeepsObjectSignature); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ParameterTypeInference_EscapedArrow_KeepsObjectSignature() { var testName = nameof(Function_ParameterTypeInference_EscapedArrow_KeepsObjectSignature); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ParameterTypeInference_DirectRotateArrayArgument() { var testName = nameof(Function_ParameterTypeInference_DirectRotateArrayArgument); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ParameterTypeInference_DirectFunctionExpression() { var testName = nameof(Function_ParameterTypeInference_DirectFunctionExpression); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ParameterTypeInference_FunctionExpressionValueEscapes() { var testName = nameof(Function_ParameterTypeInference_FunctionExpressionValueEscapes); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ParameterTypeInference_BinaryArguments() { var testName = nameof(Function_ParameterTypeInference_BinaryArguments); return ExecutionTest(testName); }

        [Fact]
        public Task Function_CallableArchitecture_SemanticBaseline() { var testName = nameof(Function_CallableArchitecture_SemanticBaseline); return ExecutionTest(testName); }

        [Fact]
        public Task Function_GeneratedConstruction_Semantics() { var testName = nameof(Function_GeneratedConstruction_Semantics); return ExecutionTest(testName); }

        [Fact]
        public Task Function_BoundFunctionObject_UnifiedTargets() { var testName = nameof(Function_BoundFunctionObject_UnifiedTargets); return ExecutionTest(testName); }

        [Fact]
        public Task Function_CallableReflection_ProxyIntegration() { var testName = nameof(Function_CallableReflection_ProxyIntegration); return ExecutionTest(testName); }

        [Fact]
        public Task Function_CallableArchitecture_InferredSignatureBaseline() { var testName = nameof(Function_CallableArchitecture_InferredSignatureBaseline); return ExecutionTest(testName); }

        // ABI optimization tests: non-capturing functions should NOT have scopes parameter
        [Fact]
        public Task Function_NoCapture_NoScopesParameter() { var testName = nameof(Function_NoCapture_NoScopesParameter); return ExecutionTest(testName); }

        [Fact]
        public Task Function_Capture_HasScopesParameter() { var testName = nameof(Function_Capture_HasScopesParameter); return ExecutionTest(testName); }

        [Fact]
        public Task Arrow_NoCapture_NoScopesParameter() { var testName = nameof(Arrow_NoCapture_NoScopesParameter); return ExecutionTest(testName); }

        [Fact]
        public Task Arrow_Capture_HasScopesParameter() { var testName = nameof(Arrow_Capture_HasScopesParameter); return ExecutionTest(testName); }

        [Fact]
        public Task Function_StableConstCallable_Direct() { var testName = nameof(Function_StableConstCallable_Direct); return ExecutionTest(testName); }

        [Fact]
        public Task Function_StableConstCallable_Fallbacks() { var testName = nameof(Function_StableConstCallable_Fallbacks); return ExecutionTest(testName); }

        [Fact]
        public Task Function_StableConstCallable_TemporalDeadZone() { var testName = nameof(Function_StableConstCallable_TemporalDeadZone); return ExecutionTest(testName); }

        [Fact]
        public Task Function_CallableMaterialization_IdentityAndCaptures() { var testName = nameof(Function_CallableMaterialization_IdentityAndCaptures); return ExecutionTest(testName); }

        [Fact]
        public Task Function_CallableMaterialization_WithCallSite() { var testName = nameof(Function_CallableMaterialization_WithCallSite); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ExplicitReceiverAbi() { var testName = nameof(Function_ExplicitReceiverAbi); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ConstructorShape_GraphNode() { var testName = nameof(Function_ConstructorShape_GraphNode); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ConstructorShape_GuardedParameterRead() { var testName = nameof(Function_ConstructorShape_GuardedParameterRead); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ConstructorShape_MutationFallback() { var testName = nameof(Function_ConstructorShape_MutationFallback); return ExecutionTest(testName); }

        [Fact]
        public Task Function_ConstructorShape_PrototypeSetSemantics() { var testName = nameof(Function_ConstructorShape_PrototypeSetSemantics); return ExecutionTest(testName); }

        [Fact]
        public void Function_DuplicateSameArityArrayPatternDeclarationsPreserveLastCallableNameAndClosures()
        {
            AssertParameterCapture(nameof(Function_DuplicateSameArityArrayPatternDeclarationsPreserveLastCallableNameAndClosures), """
                const beforeDeclarations = fn4([[1, 2, 3, 4]]);
                function fn4([overwritten]) { return () => -100; }
                const chosen = fn4;
                function fn4([[x, y, ...z]]) { return () => ++x + y + z.length; }
                assert.sameValue(fn4.name, "fn4");
                assert.sameValue(chosen.name, "fn4");
                assert.sameValue(fn4.length, 1);
                assert.sameValue(chosen, fn4);
                const other = chosen([[10, 20, 30]]);
                assert.sameValue(beforeDeclarations(), 6);
                assert.sameValue(other(), 32);
                assert.sameValue(beforeDeclarations(), 7);
                assert.sameValue(other(), 33);
                assert.sameValue(fn4([[4, 5]])(), 10);
                assert.sameValue(fn4.name, "fn4");
                """);
        }

        [Fact]
        public void Function_RestArrayPatternParametersRemainCapturedAfterReturn()
        {
            AssertParameterCapture(nameof(Function_RestArrayPatternParametersRemainCapturedAfterReturn), """
                function f(...[a, b]) { return () => a + b; }
                const first = f(1, 2), second = f(10, 20);
                assert.sameValue(first(), 3);
                assert.sameValue(second(), 30);
                assert.sameValue(first(), 3);
                function defaults(...[a = 4, b = 5]) {
                  return () => { a++; return a + b; };
                }
                const omitted = defaults();
                assert.sameValue(omitted(), 10);
                assert.sameValue(omitted(), 11);
                assert.sameValue(defaults(0, 2)(), 3);
                assert.sameValue(f.length, 0);
                """);
        }

        [Fact]
        public void Function_RestObjectPatternParametersRemainCapturedAfterReturn()
        {
            AssertParameterCapture(nameof(Function_RestObjectPatternParametersRemainCapturedAfterReturn), """
                function f(...{ 0: first, 1: second = 8, length: count }) {
                  return () => first + second + count;
                }
                const one = f(3), two = f(5, 7, 99);
                assert.sameValue(one(), 12);
                assert.sameValue(two(), 15);
                assert.sameValue(one(), 12);
                assert.sameValue(f.length, 0);
                """);
        }

        [Fact]
        public void Function_ArrowRestArrayAndObjectPatternParametersRemainCapturedAfterReturn()
        {
            AssertParameterCapture(nameof(Function_ArrowRestArrayAndObjectPatternParametersRemainCapturedAfterReturn), """
                const g = (...[x]) => () => x;
                const first = g(7), second = g(11);
                assert.sameValue(first(), 7);
                assert.sameValue(second(), 11);
                assert.sameValue(first(), 7);
                const defaults = (...[x = 9]) => () => ++x;
                const omitted = defaults();
                assert.sameValue(omitted(), 10);
                assert.sameValue(omitted(), 11);
                const object = (...{ 0: x = 4, length: count }) => () => x + count;
                const empty = object(), populated = object(7, 8);
                assert.sameValue(empty(), 4);
                assert.sameValue(populated(), 9);
                assert.sameValue(empty(), 4);
                assert.sameValue(g.length, 0);
                assert.sameValue(object.length, 0);
                """);
        }

        private static void AssertParameterCapture(string name, string source)
        {
            var result = Test262SharedAssertHarness.CompileAndExecute(
                name, "FunctionParameterCapture",
                _ => (source, System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), name + ".js")));
            Assert.Null(result.UnhandledException);
            Assert.Empty(result.Output);
        }
    }
}
