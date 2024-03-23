using System;
using System.Linq;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Tabs.Commands.Cmd.Impl
{
#if KDEBUGGER_DEV
    [CreateAssetMenu(menuName = MenuPaths.INTERNAL_MODULES + "Debug Cmd VisualParameter Element Overrider", fileName = "Debug Cmd VisualParameter Element Overrider", order = MenuPaths.ITEM_ORDER_INTERNAL_MODULES)]
#endif
    public sealed class VisualParameterDebugCmdElementOverrider : DebugScriptableObject
    {
        [SerializeField] private Override[] _overrides;
        
        internal Override[] Overrides => _overrides;

        public Sprite GetIcon(Type type)
        {
            return _overrides.FirstOrDefault(t => t.Types.Contains(type)).Icon;
        }

        public Override GetOverride(Type type)
        {
            return _overrides.FirstOrDefault(t => t.Types.Contains(type));
        }
        
        [Serializable]
        public struct Override
        {
            [TypeField]
            [SerializeField] private string[] _types;
            
            [Space]
            [SerializeField] private Sprite _icon;
            [SerializeField] private bool _vertical;
            
            internal Type[] Types => _types.Select(Type.GetType).ToArray();
            public Sprite Icon => _icon;
            public bool Vertical => _vertical;
        }
    }
}