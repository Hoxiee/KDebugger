using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.UI.Components.UI;
using TMPro;
using UnityEngine;

namespace KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.UI
{
    [DisallowMultipleComponent]
    public sealed class KCmdGroup : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private KGroupCollapse _groupCollapse;
        [SerializeField] private RectTransform _content;
        
        private readonly IList<KCmdBase> _commands = new List<KCmdBase>();
        public IReadOnlyList<KCmdBase> Commands => new ReadOnlyCollection<KCmdBase>(_commands);
        
        public void Setup(string title)
        {
            _titleText.SetText(title);

            _groupCollapse.ToggleCollapsing(KDebug.Tabs.GetCommands().Settings.CollapseGroupsByDefault);
        }
        
        public bool AddCmdFromCmdEntry(KCmdEntry entry)
        {
            if (string.IsNullOrEmpty(entry.Title) || string.IsNullOrEmpty(entry.Group)) return false;
            if (_commands.Any(t => t.CmdEntry.Title == entry.Title && t.CmdEntry.Group == entry.Group)) return false;

            var cmd = entry.IsMethod
                ? entry.Method.HasParameters
                    ? (KCmdBase) KCmdFactory.CreateActionParamsCmd(entry, _content)
                    : (KCmdBase) KCmdFactory.CreateActionCmd(entry, _content)
                : KCmdFactory.CreateDataCmd(entry, _content);

            if (!cmd)
            {
                Debug.LogError($"[KDebugger][Commands] Error when creating \"{entry.Title}\" command in \"{entry.Group}\" group");
                
                return false;
            }

            _commands.Add(cmd);

            return true;
        }
        
        public bool RemoveCmdFromCmdEntry(KCmdEntry entry)
        {
            var cmd = _commands.First(t => t.CmdEntry.Title == entry.Title && t.CmdEntry.Group == entry.Group);

            if (!cmd)
            {
                Debug.LogError($"[KDebugger][Commands] Can't remove \"{entry.Title}\" command. Command doesn't exist");
                
                return false;
            }

            _commands.Remove(cmd);

            Destroy(cmd.gameObject);
            
            return true;
        }
    }
}