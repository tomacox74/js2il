namespace JavaScriptRuntime.Modules.ESM;

internal abstract class AbstractModuleSource : JsObject
{
    protected AbstractModuleSource(string className)
    {
        ModuleSourceClassName = className;
        PrototypeChain.InitializePrototype(this, GetPrototype(RuntimeIntrinsics.Current));
    }

    private string ModuleSourceClassName { get; }

    internal static JsFunctionObject Constructor => GetConstructor(RuntimeIntrinsics.Current);

    private static ModuleSourceConstructor GetConstructor(RuntimeIntrinsics intrinsics)
        => intrinsics.GetOrCreate(
            RuntimeIntrinsicSlot.AbstractModuleSourceConstructor,
            static () => new ModuleSourceConstructor(),
            constructor =>
            {
                using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();
                Function.InitializeFunctionInstance(constructor, 0d, nameof(AbstractModuleSource), false);
                PropertyDescriptorStore.DefineOrUpdate(constructor, "prototype", new JsPropertyDescriptor
                {
                    Kind = JsPropertyDescriptorKind.Data,
                    Value = GetPrototype(intrinsics),
                    Writable = false,
                    Enumerable = false,
                    Configurable = false
                });
            });

    private static JsObject GetPrototype(RuntimeIntrinsics intrinsics)
        => intrinsics.GetOrCreate(
            RuntimeIntrinsicSlot.AbstractModuleSourcePrototype,
            static () => new JsObject(),
            prototype =>
            {
                using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();
                PrototypeChain.SetPrototype(prototype, intrinsics.ObjectPrototype);
                GlobalThis.DefineIntrinsicDataProperty(prototype, "constructor", GetConstructor(intrinsics));
                BuiltinFunction0 getter = static receiver => (receiver as AbstractModuleSource)?.ModuleSourceClassName;
                Function.InitializeFunctionInstance(getter, 0d, "get [Symbol.toStringTag]", false);
                Function.MarkUndefinedPrototype(getter);
                PropertyDescriptorStore.DefineOrUpdate(prototype, Symbol.toStringTag.DebugId, new JsPropertyDescriptor
                {
                    Kind = JsPropertyDescriptorKind.Accessor,
                    Get = getter,
                    Enumerable = false,
                    Configurable = true
                });
            });

    private sealed class ModuleSourceConstructor : JsFunctionObject
    {
        public override bool IsConstructor => true;
        internal override bool SelectsConstructedPrototype => true;

        protected override object? CallCore(object? thisArgument, in JsCallArguments arguments)
            => throw new TypeError("AbstractModuleSource cannot be invoked directly");

        protected override object? ConstructCore(in JsCallArguments arguments, object? newTarget)
            => throw new TypeError("AbstractModuleSource cannot be constructed directly");
    }
}
