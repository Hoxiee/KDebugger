using System;
using KDebugger.Packages.Essentials.Tabs.Commands;
using KDebugger.Packages.Essentials.Tabs.Commands.View.Commands;
using KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.Systems.TabSystem;
using UnityEngine;

namespace KDebugger.Packages.Essentials.Tabs.Commands
{
    public sealed class KTabCommandsControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();
        
        [Header("Views")]
        [SerializeField] private KCommands _commands;

        public TabSettings Settings => _settings;
        
        public override string Id => TAB_ID;
        
        public const string TAB_ID = KDebugConst.TAB_PREFIX + "commands";
        
        public void ShowCmdGroup(string title)
        {
            _commands.ShowGroup(title);
        }
        
        public void HideCmdGroup(string title)
        {
            _commands.HideGroup(title);
        }
        
        public void RemoveCmdGroup(string groupName)
        {
            _commands.RemoveGroup(groupName);
        }
        
        public bool TryGetCmd(out KCmdBase cmd, KCmdEntry entry)
        {
            return _commands.TryGetCmd(out cmd, entry);
        }
        
        public bool TryGetCmd(out KCmdBase cmd, string title, string group)
        {
            return _commands.TryGetCmd(out cmd, title, group);
        }
        
        public KCmdBase GetCmd(KCmdEntry entry)
        {
            return _commands.GetCmd(entry);
        }
        
        public KCmdBase GetCmd(string title, string group)
        {
            return _commands.GetCmd(title, group);
        }
        
        public bool ContainsCmd(KCmdEntry entry)
        {
            return _commands.ContainsCmd(entry);
        }
        
        public bool ContainsCmd(string title, string group)
        {
            return _commands.ContainsCmd(title, group);
        }
        
        public bool AddCmd(KCmdEntry entry)
        {
            return _commands.AddCmd(entry);
        }
        
        public bool RemoveCmd(KCmdEntry entry)
        {
            return _commands.RemoveCmd(entry);
        }
        
        public bool RemoveCmd(string title, string group)
        {
            return _commands.RemoveCmd(title, group);
        }
        
        public bool ReplaceCmd(KCmdEntry oldEntry, KCmdEntry newEntry)
        {
            return _commands.ReplaceCmd(oldEntry, newEntry);
        }
        
        public bool ReplaceCmd(string title, string group, KCmdEntry newEntry)
        {
            return _commands.ReplaceCmd(title, group, newEntry);
        }
        
        public bool RenameCmd(KCmdEntry entry, string newName)
        {
            return _commands.RenameCmd(entry, newName);
        }
        
        [Serializable]
        public class TabSettings : KTabSettings
        {
            [SerializeField] private bool _collapseGroupsByDefault = false;
            
            public bool CollapseGroupsByDefault => _collapseGroupsByDefault;
        }
    }
}

public static class KTabCommandsControlExtension
{
    public static KTabCommandsControl GetCommands(this KDebug.KDebugPanelTabs _)
    {
        return KDebug.DebugPanel.TabController.GetTabControl<KTabCommandsControl>(KTabCommandsControl.TAB_ID);
    }
}