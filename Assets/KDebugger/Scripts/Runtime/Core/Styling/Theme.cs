using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.TriInspector;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Core.Styling
{
    [HideMonoScript]
    [CreateAssetMenu(menuName = "KDebugger/Theme", fileName = "New Theme", order = 111)]
    public sealed class Theme : DebugScriptableObject, IDebugService
    {
        // [SerializeField] private 
    }
}