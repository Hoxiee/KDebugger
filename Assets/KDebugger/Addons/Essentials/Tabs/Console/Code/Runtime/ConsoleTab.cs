using KDebugger.Services.Panel;
using KDebugger.Services.Tabs;
using KDebugger.Tabs;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs
{
    public sealed class ConsoleTab : DebugTab
    {
        public TabAPI API { get; private set; }
        
        #region Tab Callbacks
        
        protected override void OnSetup(TabController controller)
        {
            API = new TabAPI(this);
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
        
        // API can have any scope. It is desirable to specify private, so that it is possible to access the API
        // only through a layer in the form of an internal TabAPI class.

        
        
        #endregion
        
        public readonly struct TabAPI
        {
            private readonly ConsoleTab _tab;
        
            public TabAPI(ConsoleTab tab)
            {
                _tab = tab;
            }
            
            // API methods here.
        }
    }
}

public sealed partial class DebugToolsContainer
{
    private ConsoleTab.TabAPI _console;
    
    public ConsoleTab.TabAPI Console => _console.Equals(default)
        ? _console = KDebug.Services.Resolve<IDebugPanel>().Tabs.Get<ConsoleTab>().API
        : _console = new ConsoleTab.TabAPI();
}