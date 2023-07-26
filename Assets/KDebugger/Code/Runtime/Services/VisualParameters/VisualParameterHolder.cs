using System;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.VisualParameters.Parameters.Base;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.VisualParameters
{
#if KDEBUGGER_DEV
    [CreateAssetMenu(menuName = MenuPaths.INTERNAL + "Visual Parameter Holder", fileName = "Visual Parameters", order = 111)]
#endif
    [HideMonoScript]
    public sealed class VisualParameterHolder : DebugScriptableObject, IDebugService
    {
        [SerializeField] private VisualParameterBase _fallbackParameter = null;
        [SerializeField] private VisualParameterBase[] _parameters = Array.Empty<VisualParameterBase>();
        
        public VisualParameterBase FallbackParameter => _fallbackParameter;
        public VisualParameterBase[] Parameters => _parameters;
        
        public const float INTEGER_DRAG_DELTA = 1f / 2f;
        public const float DECIMAL_DRAG_DELTA = 1f / 51f;
        
        public VisualParameterBase GetParameter(Type type)
        {
            foreach (var parameter in Parameters)
            {
                if (parameter.CanBind(type))
                {
                    return parameter;
                }
            }
            
            return FallbackParameter;
        }
        
        public T GetParameter<T>() where T : VisualParameterBase
        {
            foreach (var parameter in Parameters)
            {
                if (parameter.CanBind(typeof(T)))
                {
                    return parameter as T;
                }
            }
            
            return FallbackParameter as T;
        }
    }
}