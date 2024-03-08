using KDebugger.Services.VisualParameters.Parameters;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.VisualParameters
{
    [CreateAssetMenu(menuName = MenuPaths.DEV_PROVIDERS + "Visual Parameter Provider", fileName = "Visual Parameter Provider", order = MenuPaths.ITEM_ORDER_DEV)]
    public sealed class VisualParameterProvider : DebugScriptableObject
    {
        [SerializeField] private VisualParameter[] _parameters;
        
        public VisualParameter[] Parameters => _parameters;
    }
}