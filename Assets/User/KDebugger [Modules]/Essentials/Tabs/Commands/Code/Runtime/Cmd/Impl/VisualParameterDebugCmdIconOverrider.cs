using System;
using System.Linq;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Tabs.Commands.Cmd.Impl
{
#if KDEBUGGER_DEV
    [CreateAssetMenu(menuName = MenuPaths.INTERNAL_MODULES + "Debug Cmd VisualParameter Icon Overrider", fileName = "Debug Cmd VisualParameter Icon Overrider", order = MenuPaths.ITEM_ORDER_INTERNAL_MODULES)]
#endif
    public sealed class VisualParameterDebugCmdIconOverrider : DebugScriptableObject
    {
        [SerializeField] private IconOverride[] _overrides;
        
        public IconOverride[] Overrides => _overrides;

        public Sprite GetIcon(Type type)
        {
            return _overrides.FirstOrDefault(t => t.Types.Contains(type)).Icon;
        }
        
        [Serializable]
        public struct IconOverride
        {
            [TypeField]
            [SerializeField] private string[] _types;
            [SerializeField] private Sprite _icon;
            
            public Type[] Types => _types.Select(Type.GetType).ToArray();
            public Sprite Icon => _icon;
        }
    }
}