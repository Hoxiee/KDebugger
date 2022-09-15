using System.Collections.Generic;
using System.Linq;
using Kato.KDebugger.Tabs.Commands.Cmd;
using TMPro;
using UnityEngine;

namespace Kato.KDebugger.Tabs.Commands
{
    [DisallowMultipleComponent]
    public sealed class KCmdBlock : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private RectTransform _commandContent;
        
        public IList<KCmdEntry> Commands { get; private set; } = new List<KCmdEntry>();

        private KActionCmd _actionCmd;
        private KActionArgsCmd _actionParamsCmd;
        private KDataBoundCmd[] _dataCmds;

        public void Setup(string title)
        {
            _titleText.SetText(title);
        }

        public void AddCmdEntry(KCmdEntry entry)
        {
            if (string.IsNullOrEmpty(entry.Title)) return;
            if (string.IsNullOrEmpty(entry.Category)) return;
            if (Commands.Any(t => t.Title == entry.Title)) return;

            var cmd = entry.IsMethod
                ? (KCmd) (entry.Method.HasParameters
                    ? CreateActionParamsCmd(entry)
                    : CreateActionCmd(entry))
                : CreateDataCmd(entry);

            if (!cmd)
            {
                Debug.LogError($"[KDebugger][Commands] Error when creating \"{entry.Title}\" command in \"{entry.Category}\" category");
                
                return;
            }

            Commands.Add(entry);
        }

        public void RemoveCmdEntry(KCmdEntry entry)
        {
            if (!Commands.Contains(entry)) return;
            
            
            
            Commands.Remove(entry);
        }

        private KActionCmd CreateActionCmd(KCmdEntry entry)
        {
            _actionCmd ??= Resources.LoadAll<KActionCmd>(KTabCommandsConst.CmdActionsPath).FirstOrDefault();

            var cmd = Instantiate(_actionCmd, _commandContent, false);
            cmd.SetCmdEntry(entry);
            cmd.Setup(entry.Title, entry.Method);
            cmd.name = $"{entry.Title} [Action]";

            return cmd;
        }

        private KActionArgsCmd CreateActionParamsCmd(KCmdEntry entry)
        {
            _actionParamsCmd ??= Resources.LoadAll<KActionArgsCmd>(KTabCommandsConst.CmdActionsPath).FirstOrDefault();

            var cmd = Instantiate(_actionParamsCmd, _commandContent, false);
            cmd.SetCmdEntry(entry);
            cmd.Setup(entry.Title, entry.Method);
            cmd.name = $"{entry.Title} [Action ({string.Join(", ", entry.Method.Parameters.Select(p => p.ParameterType.Name))})]";

            return cmd;
        }

        private KDataBoundCmd CreateDataCmd(KCmdEntry entry)
        {
            _dataCmds ??= Resources.LoadAll<KDataBoundCmd>(KTabCommandsConst.CmdDataPath);
            
            var cmdObject = _dataCmds.FirstOrDefault(c => c.CanBind(entry.Property.PropertyType));

            if (!cmdObject)
            {
                Debug.LogError($"[KDebugger][Commands] Type is not supported");

                return null;
            }
            
            var cmd = Instantiate(cmdObject, _commandContent, false);
            cmd.SetCmdEntry(entry);
            cmd.Bind(entry.Title, entry.Property);
            cmd.name = $"{entry.Title} [{entry.Property.PropertyType.Name}]";

            return cmd;
        }
    }
}