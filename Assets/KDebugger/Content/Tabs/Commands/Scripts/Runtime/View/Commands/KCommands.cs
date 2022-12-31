using System.Collections.Generic;
using System.Linq;
using KDebugger.Packages.KDebugger_Main.Tabs.Commands.Scripts.Runtime.View.Commands;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.Tabs.Commands.View.Commands.UI;
using UnityEngine;

namespace KDebugger.Tabs.Commands.View.Commands
{
    [DisallowMultipleComponent]
    public sealed class KCommands : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private KCmdGroup _cmdGroupPrefab;

        [Header("Components")]
        [SerializeField] private RectTransform _cmdGroupContainer;

        private readonly Dictionary<string, KCmdGroup> _groups = new Dictionary<string, KCmdGroup>();

        internal bool TryGetCmdGroup(out KCmdGroup group, string groupName)
        {
            group = GetCmdGroup(groupName);

            return group;
        }

        internal KCmdGroup GetCmdGroup(string groupName)
        {
            groupName = groupName.ToLower();

            return _groups.ContainsKey(groupName) 
                ? _groups[groupName] 
                : null;
        }

        public void ShowCmdGroup(string groupName)
        {
            if (TryGetCmdGroup(out var group, groupName))
            {
                group.gameObject.SetActive(true);
            }
        }

        public void HideCmdGroup(string groupName)
        {
            if (TryGetCmdGroup(out var group, groupName))
            {
                group.gameObject.SetActive(false);
            }
        }

        public void RemoveCmdGroup(string groupName)
        {
            if (TryGetCmdGroup(out var group, groupName))
            {
                foreach (var cmd in group.Commands)
                {
                    RemoveCmd(cmd.CmdEntry);
                }
            }
        }

        public bool TryGetCmd(out KCmdBase cmd, KCmdEntry entry)
        {
            return TryGetCmd(out cmd, entry.Title, entry.Group);
        }

        public bool TryGetCmd(out KCmdBase cmd, string title, string groupName)
        {
            cmd = GetCmd(title, groupName);

            return cmd;
        }
        
        public KCmdBase GetCmd(KCmdEntry entry)
        {
            return GetCmd(entry.Title, entry.Group);
        }
        
        public KCmdBase GetCmd(string title, string groupName)
        {
            groupName = groupName.ToLower();
            
            return ContainsCmd(title, groupName)
                ? _groups[groupName].Commands.First(t => t.CmdEntry.Title == title) 
                : null;
        }
        
        public bool ContainsCmd(KCmdEntry entry)
        {
            return ContainsCmd(entry.Title, entry.Group);
        }
        
        public bool ContainsCmd(string title, string groupName)
        {
            return TryGetCmdGroup(out var group, groupName) && group.Commands.Any(t => t.CmdEntry.Title == title);
        }
        
        public bool AddCmd(KCmdEntry entry)
        {
            if (!TryGetCmdGroup(out var group, entry.Group))
            {
                group = CreateCmdGroup(entry.Group);
            }

            return group.CreateAndAddCmdFromCmdEntry(entry);
        }
        
        public bool RemoveCmd(KCmdEntry entry)
        {
            return TryGetCmdGroup(out var group, entry.Group) && group.RemoveAndDestroyCmdFromCmdEntry(entry);
        }

        public bool RemoveCmd(string title, string groupName)
        {
            return TryGetCmd(out var cmd, title, groupName) && RemoveCmd(cmd.CmdEntry);
        }
        
        public bool ReplaceCmd(KCmdEntry oldEntry, KCmdEntry newEntry)
        {
            return RemoveCmd(oldEntry) && AddCmd(newEntry);
        }
        
        public bool ReplaceCmd(string title, string group, KCmdEntry newEntry)
        {
            return RemoveCmd(title, group) && AddCmd(newEntry);
        }
        
        public bool RenameCmd(KCmdEntry entry, string newName)
        {
            if (!TryGetCmd(out var cmd, entry)) return false;
            
            cmd.Title.SetText(newName);
            
            return true;
        }
        
        private KCmdGroup CreateCmdGroup(string title)
        {
            if (_groups.ContainsKey(title.ToLower())) return null;

            var group = Instantiate(_cmdGroupPrefab, _cmdGroupContainer, false);

            group.Setup(title);
            group.name = title.ToUpper();

            _groups.Add(title.ToLower(), group);

            return _groups[title.ToLower()];
        }
    }
}
