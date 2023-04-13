using KDebugger.Plugins.TriInspector;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Core.Theme
{
    [HideMonoScript]
    [CreateAssetMenu(menuName = "KDebugger/Style Sheet", fileName = "New StyleSheet", order = 111)]
    public sealed class StyleSheet : DebugScriptableObject
    {
        [SerializeField] private Color _primaryColor;
        [field: SerializeField] public Color SecondaryColor { get; private set; }
    }
}