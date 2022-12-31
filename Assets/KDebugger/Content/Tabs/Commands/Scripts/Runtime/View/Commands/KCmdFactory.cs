using System.Linq;
using KDebugger.Packages.KDebugger_Main.Tabs.Commands.Scripts.Runtime.View.Commands;
using KDebugger.Tabs.Commands.View.Commands.Cmd;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using UnityEngine;

namespace KDebugger.Tabs.Commands.View.Commands
{
    public static class KCmdFactory
    {
        private static KActionCmd _actionCmdPrefab;
        private static KActionCmd ActionCmdPrefab => _actionCmdPrefab
            ? _actionCmdPrefab
            : _actionCmdPrefab = Resources.LoadAll<KActionCmd>(KTabCommandsConst.CmdActionsPath).FirstOrDefault();
        
        private static KActionParamsCmd _actionParamsCmdPrefab;
        private static KActionParamsCmd ActionParamsCmdPrefab => _actionParamsCmdPrefab
            ? _actionParamsCmdPrefab
            : _actionParamsCmdPrefab = Resources.LoadAll<KActionParamsCmd>(KTabCommandsConst.CmdActionsPath).FirstOrDefault();
        
        private static KDataBoundCmd[] _dataCmdPrefabs;
        private static KDataBoundCmd[] DataCmdPrefabs => _dataCmdPrefabs != null && _dataCmdPrefabs.Length > 0
            ? _dataCmdPrefabs
            : _dataCmdPrefabs = Resources.LoadAll<KDataBoundCmd>(KTabCommandsConst.CmdDataPath);
        
        public static KActionCmd CreateActionCmd(KCmdEntry entry, Transform content)
        {
            var cmd = Object.Instantiate(ActionCmdPrefab, content, false);
            cmd.name = $"{entry.Title} [Action]";
            
            cmd.SetCmdEntry(entry);
            cmd.Setup(entry.Title, entry.Method);

            return cmd;
        }
        
        public static KActionParamsCmd CreateActionParamsCmd(KCmdEntry entry, Transform content)
        {
            var cmd = Object.Instantiate(ActionParamsCmdPrefab, content, false);
            cmd.name = $"{entry.Title} [Action ({string.Join(", ", entry.Method.Parameters.Select(p => $"{p.ParameterType.Name} {p.Name}"))})]";
            
            cmd.SetCmdEntry(entry);
            cmd.Setup(entry.Title, entry.Method);
            
            return cmd;
        }
        
        public static KDataBoundCmd CreateDataCmd(KCmdEntry entry, Transform content)
        {
            var cmdPrefab = DataCmdPrefabs.FirstOrDefault(c => c.CanBind(entry.Property.PropertyType));

            if (!cmdPrefab)
            {
                Debug.LogError($"[KDebugger][Commands] Type \"{entry.Property.PropertyType}\" is not supported");

                return null;
            }

            var cmd = Object.Instantiate(cmdPrefab, content, false);
            cmd.name = $"{entry.Title} [{entry.Property.PropertyType.Name}]";
            
            cmd.SetCmdEntry(entry);
            cmd.Bind(entry.Title, entry.Property);

            return cmd;
        }
    }
}