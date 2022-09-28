using System;
using System.Collections.Generic;
using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using UnityEngine;

namespace Kato.KDebugger.Tabs.Commands
{
    public sealed class KTabCommandsControl : KTabControl
    {
        [field: SerializeField]
        public TabSettings Settings { get; private set; } = new TabSettings();
        
        [Space]
        [SerializeField] private RectTransform _cmdGroupContainer;
        
        private KCmdGroup _cmdGroupPrefab;

        private readonly Dictionary<string, KCmdGroup> _groups = new Dictionary<string, KCmdGroup>();

        public const string TabId = "kdebugger.commands";

        public override string Id => TabId;

        public void ShowCmdBlock(string title)
        {
            title = title.ToLower();

            if (!_groups.ContainsKey(title)) return;

            _groups[title].gameObject.SetActive(true);
        }

        public void HideCmdBlock(string title)
        {
            title = title.ToLower();

            if (!_groups.ContainsKey(title)) return;

            _groups[title].gameObject.SetActive(false);
        }

        public bool AddCmdEntry(KCmdEntry entry)
        {
            var group = _groups.ContainsKey(entry.Group)
                ? _groups[entry.Group]
                : CreateCmdGroup(entry.Group);

            group.AddCmdEntry(entry);

            return true;
        }

        public bool RemoveCmdEntry(KCmdEntry entry)
        {
            return _groups.ContainsKey(entry.Group) && _groups[entry.Group].RemoveCmdEntry(entry);
        }

        public bool ReplaceCmdEntry(KCmdEntry oldEntry, KCmdEntry newEntry)
        {
            return RemoveCmdEntry(oldEntry) && AddCmdEntry(newEntry);
        }

        private KCmdGroup CreateCmdGroup(string title)
        {
            if (_groups.ContainsKey(title.ToLower())) return null;

            _cmdGroupPrefab ??= Resources.Load<KCmdGroup>(KTabCommandsConst.CmdGroupPath);

            var groupObj = Instantiate(_cmdGroupPrefab, _cmdGroupContainer, false);

            groupObj.Setup(title);
            groupObj.name = title.ToUpper();

            _groups.Add(title.ToLower(), groupObj);

            return _groups[title.ToLower()];
        }
        
        [Serializable]
        public class TabSettings
        {
            
        }
    }

    public static partial class KDebugExtension
    {
        public static KTabCommandsControl GetCommands(this KDebug.KDebugPanelTabs _)
        {
            return KDebug.GetTabControl<KTabCommandsControl>(KTabCommandsControl.TabId);
        }
    }
}