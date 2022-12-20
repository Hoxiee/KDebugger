using System.Collections.Generic;
using System.Linq;
using KDebugger.Tabs.Commands.View.Commands.Cmd;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.UI.Components.UI;
using TMPro;
using UnityEngine;

namespace KDebugger.Tabs.Commands.View.Commands
{
    [DisallowMultipleComponent]
    public sealed class KCmdGroup : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private RectTransform _commandContent;
        [SerializeField] private KGroupCollapse _groupCollapse;

        public IList<KCmdBase> Commands { get; private set; } = new List<KCmdBase>();

        private KActionParamsCmd _actionParamsCmd;
        
        private KActionCmd _actionCmdPrefab;
        private KActionCmd ActionCmdPrefab => _actionCmdPrefab
            ? _actionCmdPrefab
            : _actionCmdPrefab = Resources.LoadAll<KActionCmd>(KTabCommandsConst.CmdActionsPath).FirstOrDefault();
        
        private KActionParamsCmd _actionParamsCmdPrefab;
        private KActionParamsCmd ActionParamsCmdPrefab => _actionParamsCmdPrefab
            ? _actionParamsCmdPrefab
            : _actionParamsCmdPrefab = Resources.LoadAll<KActionParamsCmd>(KTabCommandsConst.CmdActionsPath).FirstOrDefault();

        private KDataBoundCmd[] _dataCmdPrefabs;
        private KDataBoundCmd[] DataCmdPrefabs => 
            _dataCmdPrefabs ?? (_dataCmdPrefabs = Resources.LoadAll<KDataBoundCmd>(KTabCommandsConst.CmdDataPath));

        public void Setup(string title)
        {
            _titleText.SetText(title);

            _groupCollapse.ToggleCollapsing(KDebug.Tabs.GetCommands().Settings.CollapseGroupsByDefault);
        }

        public bool AddCmdEntry(KCmdEntry entry)
        {
            if (string.IsNullOrEmpty(entry.Title) || string.IsNullOrEmpty(entry.Group)) return false;
            if (Commands.Any(t => t.CmdEntry.Title == entry.Title && t.CmdEntry.Group == entry.Group)) return false;

            var cmd = entry.IsMethod
                ? entry.Method.HasParameters
                    ? (KCmdBase) CreateActionParamsCmd(entry)
                    : (KCmdBase) CreateActionCmd(entry)
                : (KCmdBase) CreateDataCmd(entry);

            if (!cmd)
            {
                Debug.LogError($"[KDebugger][Commands] Error when creating \"{entry.Title}\" command in \"{entry.Group}\" group");
                
                return false;
            }

            Commands.Add(cmd);

            return true;
        }

        public bool RemoveCmdEntry(KCmdEntry entry)
        {
            var cmd = Commands.First(t => t.CmdEntry.Title == entry.Title && t.CmdEntry.Group == entry.Group);

            if (!cmd)
            {
                Debug.LogError($"[KDebugger][Commands] Can't remove \"{entry.Title}\" command. Command doesn't exist");
                
                return false;
            }

            Commands.Remove(cmd);

            Destroy(cmd.gameObject);
            
            return true;
        }

        private KActionCmd CreateActionCmd(KCmdEntry entry)
        {
            var cmd = Instantiate(ActionCmdPrefab, _commandContent, false);
            cmd.SetCmdEntry(entry);
            cmd.Setup(entry.Title, entry.Method);
            cmd.name = $"{entry.Title} [Action]";

            return cmd;
        }

        private KActionParamsCmd CreateActionParamsCmd(KCmdEntry entry)
        {
            var cmd = Instantiate(ActionParamsCmdPrefab, _commandContent, false);
            cmd.SetCmdEntry(entry);
            cmd.Setup(entry.Title, entry.Method);
            cmd.name = $"{entry.Title} [Action ({string.Join(", ", entry.Method.Parameters.Select(p => p.ParameterType.Name))})]";

            return cmd;
        }

        private KDataBoundCmd CreateDataCmd(KCmdEntry entry)
        {
            var cmdPrefab = DataCmdPrefabs.FirstOrDefault(c => c.CanBind(entry.Property.PropertyType));

            if (!cmdPrefab)
            {
                Debug.LogError($"[KDebugger][Commands] Type \"{entry.Property.PropertyType}\" is not supported");

                return null;
            }

            var cmd = Instantiate(cmdPrefab, _commandContent, false);
            cmd.SetCmdEntry(entry);
            cmd.Bind(entry.Title, entry.Property);
            cmd.name = $"{entry.Title} [{entry.Property.PropertyType.Name}]";

            return cmd;
        }
    }
}