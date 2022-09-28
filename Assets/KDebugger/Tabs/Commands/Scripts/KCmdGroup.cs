using System.Collections.Generic;
using System.Linq;
using Kato.KDebugger.Tabs.Commands.Cmd;
using TMPro;
using UnityEngine;

namespace Kato.KDebugger.Tabs.Commands
{
    [DisallowMultipleComponent]
    public sealed class KCmdGroup : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private RectTransform _commandContent;

        public IList<KCmd> Commands { get; private set; } = new List<KCmd>();

        private KActionCmd _actionCmd;
        private KActionParamsCmd _actionParamsCmd;
        private KDataBoundCmd[] _dataCmds;

        public void Setup(string title)
        {
            _titleText.SetText(title);
        }

        public bool AddCmdEntry(KCmdEntry entry)
        {
            if (string.IsNullOrEmpty(entry.Title) || string.IsNullOrEmpty(entry.Group)) return false;
            if (Commands.Any(t => t.CmdEntry.Title == entry.Title && t.CmdEntry.Group == entry.Group)) return false;

            var cmd = entry.IsMethod
                ? (KCmd) (entry.Method.HasParameters
                    ? CreateActionParamsCmd(entry)
                    : CreateActionCmd(entry))
                : CreateDataCmd(entry);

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
            _actionCmd ??= Resources.LoadAll<KActionCmd>(KTabCommandsConst.CmdActionsPath).FirstOrDefault();

            var cmd = Instantiate(_actionCmd, _commandContent, false);
            cmd.SetCmdEntry(entry);
            cmd.Setup(entry.Title, entry.Method);
            cmd.name = $"{entry.Title} [Action]";

            return cmd;
        }

        private KActionParamsCmd CreateActionParamsCmd(KCmdEntry entry)
        {
            _actionParamsCmd ??= Resources.LoadAll<KActionParamsCmd>(KTabCommandsConst.CmdActionsPath).FirstOrDefault();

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