using System;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.VisualParameters.Parameters;
using KDebugger.Workflow;
using UnityEngine;

#if UNITY_EDITOR
using KDebugger.Plugins.ShizoGames.ShizoUtility;
using System.Diagnostics;
#endif

namespace KDebugger.Services.VisualParameters
{
#if KDEBUGGER_DEV
    [CreateAssetMenu(menuName = MenuPaths.INTERNAL + "Visual Parameter Holder", fileName = "Visual Parameters", order = MenuPaths.ITEM_ORDER_INTERNAL)]
#endif
    public sealed class VisualParameterHolder : DebugScriptableObject, IDebugService
    {
        [SerializeField] private VisualParameter _fallbackParameter;
        [SerializeField] private TitleVisualParameter _titleParameter;
        
        [Space]
        [SerializeField] private VisualParameter[] _parameters = Array.Empty<VisualParameter>();
        
#if !KDEBUGGER_DEV
        [HideInInspector]
#endif
        [SerializeField] private VisualParameterProvider[] _providers = Array.Empty<VisualParameterProvider>();
        
        public VisualParameter FallbackParameter => _fallbackParameter;
        public TitleVisualParameter TitleParameter => _titleParameter;
        
#if !UNITY_EDITOR
        private VisualParameterBase[] _allParametersCache;
#endif
        
        public VisualParameter[] AllParameters
        {
            get
            {
#if !UNITY_EDITOR
                if (_allParametersCache != null) 
                {
                    return _allParametersCache;
                }
                
                _allParametersCache = new VisualParameterBase[_parameters.Length + _providers.Sum(provider => provider.Parameters.Length)];
                
                var i = 0;
                foreach (var param in _parameters)
                {
                    _allParametersCache[i++] = param;
                }
                foreach (var provider in _providers)
                {
                    foreach (var item in provider.Parameters)
                    {
                        _allParametersCache[i++] = item;
                    }
                }

                return _allParametersCache;
#else
                var arr = new VisualParameter[_parameters.Length + _providers.Sum(provider => provider.Parameters.Length)];
                
                var i = 0;
                foreach (var item in _parameters)
                {
                    arr[i++] = item;
                }
                foreach (var provider in _providers)
                {
                    foreach (var item in provider.Parameters)
                    {
                        arr[i++] = item;
                    }
                }

                return arr;
#endif
            }
        }
        
        public const float INTEGER_DRAG_DELTA = 1f / 2f;
        public const float DECIMAL_DRAG_DELTA = 1f / 51f;
        
#if UNITY_EDITOR
        [Conditional("UNITY_EDITOR")]
        [ContextMenu("Update Providers")]
        internal void Editor_UpdateProviders()
        {
            _providers = AssetDatabaseUtility.LoadAllAssetsWithType<VisualParameterProvider>();
        }
#endif

        [PublicAPI]
        [MethodImpl(256)]
        public bool HasParameter(Type type)
        {
            return AllParameters.Any(parameter => parameter.CanBind(type));
        }
        
        [PublicAPI]
        public VisualParameter GetParameter(Type type)
        {
            foreach (var parameter in AllParameters)
            {
                if (parameter.CanBind(type))
                {
                    return parameter;
                }
            }
            
            return null;
        }
        
        [PublicAPI]
        public bool TryGetParameter<T>(out VisualParameter<T> param)
        {
            foreach (var parameter in AllParameters)
            {
                if (parameter.CanBind(typeof(T)))
                {
                    if (parameter.GetType().BaseType == typeof(VisualParameter<T>))
                    {
                        param = parameter as VisualParameter<T>;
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
        public bool TryGetSpecificParameter<T>(out T param) where T : VisualParameter
        {
            foreach (var parameter in AllParameters)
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