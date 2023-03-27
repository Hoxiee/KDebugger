using System;
using System.Reflection;

namespace KDebugger.Packages.Essentials.Tabs.Commands.Helpers
{
    public sealed class KMethod
    {
        private readonly Func<object[], object> _method;

        public ParameterInfo[] Parameters { get; private set; }
        
        public bool HasParameters => Parameters != null && Parameters.Length > 0;
        
        public KMethod(Func<object[], object> method)
        {
            _method = method;

            Parameters = null;
        }

        public KMethod(object target, MethodInfo method)
        {
            _method = a => method.Invoke(target, a);

            var parameters = method.GetParameters();

            Parameters = parameters.Length == 0 ? null : parameters;
        }

        public object Invoke(object[] parameters = null)
        {
            return _method.Invoke(parameters);
        }
        
        public static implicit operator KMethod(Action action)
        {
            return new KMethod(m =>
            {
                action.Invoke();
                
                return null;
            });
        }
    }
}