using System.Linq;
using KDebugger.Core;
using KDebugger.Core.ServiceLocator;
using KDebugger.Tabs.Commands.Cmd.Impl;
using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.Serialization;

namespace KDebugger.Tabs.Commands.Cmd
{
#if KDEBUGGER_DEV
    [CreateAssetMenu(menuName = MenuPaths.INTERNAL_MODULES + "Debug Cmd Holder", fileName = "Debug Cmd Holder", order = MenuPaths.ITEM_ORDER_INTERNAL_MODULES)]
#endif
    public sealed class DebugCmdHolder : DebugScriptableObject, IDebugService
    {
        [Header("Actions Cmd")]
        [SerializeField] private ActionDebugCmd _actionCmd;
        [SerializeField] private ActionArgsDebugCmd _actionArgsCmd;
        
        [Header("Visual Parameters Cmd")]
        [SerializeField] private VisualParameterDebugCmd _visualParameterCmd;
        [FormerlySerializedAs("_visualParameterIconOverrider")] [SerializeField] private VisualParameterDebugCmdElementOverrider _visualParameterElementOverrider;
        
        [Header("Specific Cmd")]
        [SerializeField] private DebugCmdWithDataBinding[] _cmdWithDataBinding;
        
        public IDebugCmd CreateCmd(DebugCmdData data, Transform parent)
        {
            if (data.IsMethod) 
            {
                if (data.Method.HasParameters)
                {
                    return CreateActionArgsCmd(data, parent);
                }
                
                return CreateActionCmd(data, parent);
            }
            
            if (data.IsProperty)
            {
                return CreateCmdWithDataBinding(data, parent);
            }
            
            return null;
        }
        
        public ActionDebugCmd CreateActionCmd(DebugCmdData data, Transform parent)
        {
            var cmd = Instantiate(_actionCmd, parent, false);
            var cmdImpl = (IDebugCmd)cmd;
            
            cmd.name = $"{data.Title} [Action]";
            
            cmdImpl.SetData(data);
            
            cmd.Setup(data.Title, data.Method);

            return cmd;
        }
        
        public ActionArgsDebugCmd CreateActionArgsCmd(DebugCmdData data, Transform parent)
        {
            var cmd = Instantiate(_actionArgsCmd, parent, false);
            var cmdImpl = (IDebugCmd)cmd;
            
            cmd.name = $"{data.Title} [Action ({string.Join(", ", data.Method.Parameters.Select(p => $"{p.ParameterType.Name} {p.Name}"))})]";
            
            cmdImpl.SetData(data);
            
            cmd.Setup(data.Title, data.Method);

            return cmd;
        }

        public IDebugCmd CreateCmdWithDataBinding(DebugCmdData data, Transform parent)
        {
            foreach (var cmdPrefab in _cmdWithDataBinding)
            {
                if (!cmdPrefab.CanBind(data.Property.PropertyType)) continue;
                
                var cmd = Instantiate(cmdPrefab, parent, false);
                var cmdImpl = (IDebugCmd)cmd;
                
                cmd.name = $"{data.Title} [DataBinding]";
                
                cmdImpl.SetData(data);
                
                cmd.Setup(data.Property, false, null, false);
                
                return cmd;
            }

            if (KBootSettings.VisualParameters.HasParameter(data.Property.PropertyType))
            {
                var cmd = Instantiate(_visualParameterCmd, parent, false);
                var cmdImpl = (IDebugCmd)cmd;
                
                cmd.name = $"{data.Title} [VisualParameter]";
                
                cmdImpl.SetData(data);
                
                cmd.Setup(data.Title, data.Property);

                var @override = _visualParameterElementOverrider.GetOverride(data.Property.PropertyType);

                if (@override.Icon)
                {
                    cmd.ChangeIcon(@override.Icon);
                }

                if (@override.Vertical)
                {
                    cmd.ChangeToVertical();
                }

                return cmd;
            }

            return null;
        }
    }
}