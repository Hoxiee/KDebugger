using System;
using System.Collections.Generic;
using KDebugger.Systems.TabSystem;
using KDebugger.Tabs.Commands;
using KDebugger.Tabs.Commands.View.Commands;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using UnityEngine;

namespace KDebugger.Tabs.Commands
{
    public sealed class KTabCommandsControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();
        
        [Header("Views")]
        [SerializeField] private KCommands _commands;

        public TabSettings Settings => _settings;
        
        public override string Id => TabId;
        
        public const string TabId = "kdebugger.commands";
        
        private readonly Dictionary<string, KCmdGroup> _groups = new Dictionary<string, KCmdGroup>();

        public void ShowCmdGroup(string title)
        {
            _commands.ShowCmdGroup(title);
        }

        public void HideCmdGroup(string title)
        {
            _commands.HideCmdGroup(title);
        }

        public bool AddCmdEntry(KCmdEntry entry)
        {
            return _commands.AddCmdEntry(entry);
        }

        public bool RemoveCmdEntry(KCmdEntry entry)
        {
            return _commands.RemoveCmdEntry(entry);
        }

        public bool ReplaceCmdEntry(KCmdEntry oldEntry, KCmdEntry newEntry)
        {
            return _commands.ReplaceCmdEntry(oldEntry, newEntry);
        }

        [Serializable]
        public class TabSettings : KTabSettings
        {
            [SerializeField] private bool _collapseGroupsByDefault = false;
            
            public bool CollapseGroupsByDefault => _collapseGroupsByDefault;
        }
    }
}

public static partial class KDebugTabExtension
{
    public static KTabCommandsControl GetCommands(this KDebug.KDebugPanelTabs _)
    {
        return KDebug.DebugPanel.TabController.GetTabControl<KTabCommandsControl>(KTabCommandsControl.TabId);
    }
}