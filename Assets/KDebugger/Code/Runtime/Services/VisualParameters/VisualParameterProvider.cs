using KDebugger.Services.Settings;
using KDebugger.Services.VisualParameters.Parameters.Base;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.VisualParameters
{
    [CreateAssetMenu(menuName = MenuPaths.DEV_PROVIDERS + "Visual Parameters Provider", fileName = "Visual Parameters Provider", order = MenuPaths.ITEM_ORDER_DEV)]
    public sealed class VisualParameterProvider : DebugScriptableObject
    {
        [SerializeField] private VisualParameterBase[] _parameters;
        
        public VisualParameterBase[] Parameters => _parameters;

#if UNITY_EDITOR
        private void OnEnable()
        {
            if (KBootSettings.TryGetInstance(out var bootSettings))
            {
                bootSettings.VisualParameters.Editor_AddProvider(this);
            }
        }

        private void OnDestroy()
        {
            if (KBootSettings.TryGetInstance(out var bootSettings))
            {
                bootSettings.VisualParameters.Editor_RemoveNullProviders();
            }
        }
#endif
    }
}