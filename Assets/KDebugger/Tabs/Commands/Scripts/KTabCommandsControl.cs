using System;
using System.Collections.Generic;
using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using UnityEngine;

namespace Kato.KDebugger.Tabs.Commands
{
    public sealed class KTabCommandsControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();

        [Header("References")]
        [SerializeField] private KCmdGroup _cmdGroupPrefab;

        [Header("Components")]
        [SerializeField] private RectTransform _cmdGroupContainer;

        public TabSettings Settings => _settings;
        
        public override string Id => TabId;
        
        public const string TabId = "kdebugger.commands";
        
        private readonly Dictionary<string, KCmdGroup> _groups = new Dictionary<string, KCmdGroup>();

        public void ShowCmdGroup(string title)
        {
            title = title.ToLower();

            if (!_groups.ContainsKey(title)) return;

            _groups[title].gameObject.SetActive(true);
        }

        public void HideCmdGroup(string title)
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

            var group = Instantiate(_cmdGroupPrefab, _cmdGroupContainer, false);

            group.Setup(title);
            group.name = title.ToUpper();

            _groups.Add(title.ToLower(), group);

            return _groups[title.ToLower()];
        }

        [Serializable]
        public class TabSettings : KTabSettings
        {
            [SerializeField] private bool _collapseGroupsByDefault = false;
            
            public bool CollapseGroupsByDefault => _collapseGroupsByDefault;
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