using KDebugger.Services.Panel;
using KDebugger.Services.Tabs;
using KDebugger.Tabs;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs
{
    public sealed class CommandsTab : DebugTab
    {
        public TabAPI API { get; private set; }
        
        #region Tab Callbacks
        
        protected override void OnPreSetup(TabController controller)
        {
            API = new TabAPI(this);
        }
        
        protected override void OnSetup()
        {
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
        
        #region API
        
        private void AddCmd()
        {

        }
        
        private void RemoveCmd()
        {

        }
        
        #endregion
        
        public readonly struct TabAPI
        {
            private readonly CommandsTab _tab;
            
            public TabAPI(CommandsTab tab)
            {
                _tab = tab;
            }
            
            public void AddCmd()
            {
                if (!_tab) return;

                _tab.AddCmd();
            }
            
            public void RemoveCmd()
            {
                if (!_tab) return;

                _tab.RemoveCmd();
            }
        }
    }
}

public sealed partial class DebugToolsContainer
{
    private CommandsTab.TabAPI _commands;
    
    public CommandsTab.TabAPI Commands => _commands.Equals(default)
        ? _commands = KDebug.Services.Resolve<IDebugPanel>().Tabs.Get<CommandsTab>().API
        : _commands = new CommandsTab.TabAPI();
}