using System;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using UnityEngine;

namespace KDebugger.Systems.ParameterSystem
{
    [CreateAssetMenu(menuName = "KDebugger/Internal/Parameter System/Parameter Holder")]
    public sealed class KParameterHolder : ScriptableObject
    {
        [SerializeField] private KParameterBase _fallbackParameter = null;
        [SerializeField] private KParameterBase[] _parameters = Array.Empty<KParameterBase>();

        public KParameterBase[] Parameters => _parameters;
        public KParameterBase FallbackParameter => _fallbackParameter;

        public KParameterBase GetSuitableParameter(Type type)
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

        public KParameterBase GetParameter<T>()
        {
            var param = GetSuitableParameter(typeof(T));

            return param ? param : null;
        }
    }
}