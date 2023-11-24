using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.VisualParameters.Parameters;
using KDebugger.Services.VisualParameters.Parameters.Base;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.VisualParameters
{
#if KDEBUGGER_DEV
    [CreateAssetMenu(menuName = MenuPaths.INTERNAL + "Visual Parameter Holder", fileName = "Visual Parameters", order = MenuPaths.ITEM_ORDER_INTERNAL)]
#endif
    [HideMonoScript]
    public sealed class VisualParameterHolder : DebugScriptableObject, IDebugService
    {
        [SerializeField] private VisualParameterBase _fallbackParameter;
        [SerializeField] private TitleVisualParameter _titleParameter;
        
        [Space]
        [SerializeField] private VisualParameterBase[] _parameters = Array.Empty<VisualParameterBase>();
        
#if KDEBUGGER_DEV
        [ReadOnly]
        [ListDrawerSettings(AlwaysExpanded = true, HideAddButton = true, HideRemoveButton = true)]
#else
        [HideInInspector]
#endif
        [SerializeField] private List<VisualParameterProvider> _providers = new List<VisualParameterProvider>();
        
        public VisualParameterBase FallbackParameter => _fallbackParameter;
        public TitleVisualParameter TitleParameter => _titleParameter;
        public VisualParameterBase[] Parameters
        {
            get
            {
                var list = new List<VisualParameterBase>(_parameters);

                foreach (var provider in _providers)
                {
                    if (provider.Parameters != null)
                    {
                        list.AddRange(provider.Parameters);
                    }
                }
                
                return list.ToArray();
            }
        }
        
        public const float INTEGER_DRAG_DELTA = 1f / 2f;
        public const float DECIMAL_DRAG_DELTA = 1f / 51f;
        
#if UNITY_EDITOR
        internal void Editor_AddProvider(VisualParameterProvider provider)
        {
            if (_providers.Contains(provider)) return;
            
            _providers.Add(provider);
        }
        
        internal void Editor_RemoveNullProviders()
        {
            for (var i = 0; i < _providers.Count; i++)
            {
                if (_providers[i] == null)
                {
                    _providers.RemoveAt(i);
                }
            }
        }
#endif
        
        [PublicAPI]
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
        
        [PublicAPI]
        public bool TryGetParameter<T>(out VisualParameterBase<T> param)
        {
            foreach (var parameter in Parameters)
            {
                if (parameter.CanBind(typeof(T)))
                {
                    if (parameter.GetType().BaseType == typeof(VisualParameterBase<T>))
                    {
                        param = parameter as VisualParameterBase<T>;
                    }
                    else
                    {
                        param = null;

                        return false;
                    }
                    
                    return true;
                }
            }
            
            param = null;
            
            return false;
        }
        
        [PublicAPI]
        public bool TryGetSpecificParameter<T>(out T param) where T : VisualParameterBase
        {
            foreach (var parameter in Parameters)
            {
                if (parameter.GetType() == typeof(T))
                {
                    param = parameter as T;
                    
                    return true;
                }
            }

            param = null;

            return false;
        }
    }
}