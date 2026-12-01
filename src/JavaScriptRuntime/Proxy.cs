using System;

namespace JavaScriptRuntime
{
    /// <summary>
    /// ECMAScript Proxy exotic object supporting the currently implemented trap surface.
    /// </summary>
    /// <remarks>
    /// This type intentionally does not inherit <see cref="JsObject"/>. Generic
    /// <see cref="JsObject"/> shape/slot fast paths would observe local storage instead
    /// of dispatching Proxy internal operations through its handler, target, and
    /// invariant checks.
    /// </remarks>
    [IntrinsicObject("Proxy")]
    public sealed class Proxy
    {
        private static readonly BuiltinFunction2 _revocableValue =
            static (_, target, handler) => revocable(target, handler);

        private object? _target;
        private object? _handler;
        private readonly bool _isCallableTarget;

        internal static void ConfigureIntrinsicSurface(object constructorValue)
        {
            using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();

            Function.InitializeFunctionInstance(constructorValue, 2d, "Proxy");
            Function.MarkConstructible(constructorValue);
            Function.MarkUndefinedPrototype(constructorValue);
            Function.InitializeFunctionInstance(
                _revocableValue,
                2d,
                "revocable",
                requiresInvocationContext: false);
            Function.MarkUndefinedPrototype(_revocableValue);
            PropertyDescriptorStore.DefineOrUpdate(constructorValue, "revocable", new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = true,
                Writable = true,
                Value = _revocableValue
            });
        }

        internal static bool IsObjectLikeValue(object? value)
        {
            if (value is null || value is JsNull)
            {
                return false;
            }

            var valueType = TypeUtilities.TypeofValue(value);
            return valueType == "object" || valueType == "function";
        }

        internal static bool IsCallableValue(object? value)
            => CallableOperations.IsCallable(value);

        public Proxy(object? target, object? handler)
        {
            if (!IsObjectLikeValue(target))
            {
                throw new TypeError("Proxy target must be an object");
            }

            if (!IsObjectLikeValue(handler))
            {
                throw new TypeError("Proxy handler must be an object");
            }

            _isCallableTarget = IsCallableValue(target);
            _target = target;
            _handler = handler;
        }

        internal object Target => _target!;

        internal object Handler => _handler!;

        internal bool IsCallableTarget => _isCallableTarget;

        internal object GetTarget(string operation)
        {
            EnsureNotRevoked(operation);
            return _target!;
        }

        internal void EnsureNotRevoked(string operation)
        {
            if (_target is null || _handler is null)
            {
                throw new TypeError($"Cannot perform '{operation}' on a proxy that has been revoked");
            }
        }

        internal bool TryInvokeTrap(string trapName, string operation, object?[] args, out object? result)
        {
            EnsureNotRevoked(operation);

            var handler = _handler;
            if (handler is null)
            {
                throw new TypeError($"Cannot perform '{operation}' on a proxy that has been revoked");
            }

            var trap = ObjectRuntime.GetProperty(handler, trapName);
            if (trap is null || trap is JsNull)
            {
                result = null;
                return false;
            }

            if (!CallableOperations.IsCallable(trap))
            {
                throw new TypeError($"Proxy {trapName} trap is not callable");
            }

            result = CallableOperations.Call(trap, handler, args);
            return true;
        }

        internal void Revoke()
        {
            _target = null;
            _handler = null;
        }

        public static object revocable(object? target, object? handler)
        {
            var proxy = new Proxy(target, handler);
            var result = new JsObject();
            result["proxy"] = proxy;
            BuiltinFunction0 revoke = thisArgument =>
            {
                proxy.Revoke();
                return null;
            };
            Function.InitializeFunctionInstance(
                revoke,
                0d,
                string.Empty,
                requiresInvocationContext: false);
            Function.MarkUndefinedPrototype(revoke);
            result["revoke"] = revoke;
            return result;
        }
    }
}
