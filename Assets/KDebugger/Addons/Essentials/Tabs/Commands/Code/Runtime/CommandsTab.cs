using System;
using JetBrains.Annotations;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Tabs;
using KDebugger.Tabs;
using KDebugger.Tabs.Commands.Views.Main;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs
{
    [DeclareFoldoutGroup("Views", Expanded = true)]
    [DeclareFoldoutGroup("Popups", Expanded = true)]
    [DeclareFoldoutGroup("Other", Expanded = true)]
    public sealed class CommandsTab : DebugTab, IDebugTabSettings
    {
        public TabAPI API { get; private set; }
        public DebugTabSettings Settings { get; set; } = new TabSettings();
        
        [GroupNext("Views")]
        [SerializeField] private CommandsTabMainView _mainView;
        
        [UnGroupNext]
        
        #region Tab Callbacks
        
        protected override void OnPreSetup(TabController controller)
        {
            API = new TabAPI(this, (TabSettings) Settings);
        }
        
        protected override void OnSetup()
        {
            _mainView.Setup(this);
        }
        
        protected override void OnDispose()
        {
        }
        
        internal override void OnTabEnter()
        {
        }
        
        internal override void OnTabExit()
        {
        }
        
        internal override void OnTabReload()
        {
        }
        
        #endregion
        
        #region Private API

        // API for use within this class.
        
        

        #endregion
        
        #region Internal API
        
        // API used inside the module by other elements of this module,
        // it is recommended to mark all methods in this block with the access modifier internal.
        
        
        
        #endregion
        
        [PublicAPI]
        public readonly struct TabAPI
        {
            internal readonly CommandsTab TabInstance;
            internal readonly TabSettings TabSettings;
            
            public bool Available => (bool) TabInstance;
            
            public TabAPI(CommandsTab tab, TabSettings settings)
            {
                TabInstance = tab;
                TabSettings = settings;
            }
            
            // API methods here.
            
            public void AddCmd()
            {
                // TabInstance._mainView.AddCmd();
            }
            
            public void RemoveCmd()
            {
                // TabInstance._mainView.RemoveCmd();
            }
        }
        
        [Serializable]
        public sealed class TabSettings : DebugTabSettings 
        {
            
        }
    }
}

public sealed partial class DebugTabsContainer
{
    private CommandsTab.TabAPI _commands;
    
    public CommandsTab.TabAPI Commands => !_commands.Available
        ? _commands = Tabs.Has<CommandsTab>()
            ? Tabs.Get<CommandsTab>().API
            : default
        : _commands;
}