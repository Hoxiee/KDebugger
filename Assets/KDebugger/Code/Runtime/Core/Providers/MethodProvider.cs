using System;
using System.Reflection;

namespace KDebugger.Core.Providers
{
    public sealed class MethodProvider
    {
        private readonly Func<object[], object> _method;

        public ParameterInfo[] Parameters { get; private set; }
        
        public bool HasParameters => Parameters != null && Parameters.Length > 0;
        
        public MethodProvider(Func<object[], object> method)
        {
            _method = method;

            Parameters = null;
        }

        public MethodProvider(object target, MethodBase method)
        {
            _method = a => method.Invoke(target, a);

            var parameters = method.GetParameters();

            Parameters = parameters.Length == 0 ? null : parameters;
        }

        public object Invoke(object[] parameters = null)
        {
            return _method.Invoke(parameters);
        }
        
        public static implicit operator MethodProvider(Action action)
        {
            return new MethodProvider(m =>
            {
                action.Invoke();
                
                return null;
            });
        }
    }
}