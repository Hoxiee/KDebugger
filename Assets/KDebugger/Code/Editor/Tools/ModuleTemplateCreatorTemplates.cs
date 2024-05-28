namespace KDebugger.Editor.Tools
{
    internal static class ModuleTemplateCreatorTemplates
    {
        public const string TAB_CONTENT = @"using System;
using JetBrains.Annotations;
using KDebugger.Core;
using KDebugger.Services.Panel.Tabs;
using KDebugger.Tabs;
using KDebugger.Tabs.{Tab}.Views;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs
{
    public sealed class {Tab}Tab : DebugTab, IDebugTabSettings
    {
        // Path to the root folder of resources related to this tab.
        public const string RESOURCES_ROOT = ""KDebugger/Modules/{PackageId}/Tabs/{Tab}"";
        
        public override string ModuleName => ""{PackageId}"";
                
        public TabAPI API { get; private set; }
        public DebugTabSettings Settings { get; set; } = new TabSettings();
        
        [Title(""Views"")]
        [SerializeField] private {Tab}TabMainView _mainView;
        
        #region Tab Callbacks
        
        // Callback for initial installation when not all components have been loaded yet.
        protected override void OnSetup(TabController controller)
        {
            API = new TabAPI(this, (TabSettings) Settings);
        }
        
        // Callback to initialize all views. Most components are already loaded by this time.
        protected override void OnSetupViews()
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
            _mainView.Refresh();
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
            internal readonly {Tab}Tab TabInstance;
            internal readonly TabSettings TabSettings;
            
            public bool Available => (bool) TabInstance;
            
            public TabAPI({Tab}Tab tab, TabSettings settings)
            {
                TabInstance = tab;
                TabSettings = settings;
            }
            
            // API methods here.
            
            
        }
        
        [Serializable]
        public sealed class TabSettings : DebugTabSettings 
        {
            // Settings here.
            
            
        }
    }
}

// Adds a tab to a shared container for access via `KDebug.Tabs`
public sealed partial class DebugTabsContainer
{
    private {Tab}Tab.TabAPI {TabField};
    
    public {Tab}Tab.TabAPI {Tab} => !{TabField}.Available
        ? {TabField} = Tabs.Has<{Tab}Tab>()
            ? Tabs.Get<{Tab}Tab>().API
            : default
        : {TabField};
}";

        public const string TAB_MAIN_VIEW_CONTENT = @"using KDebugger.Services.Panel.Tabs;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs.{Tab}.Views
{
    internal sealed class {Tab}TabMainView : DebugTabView<{Tab}Tab>
    {
        protected override void OnSetup()
        {
            
        }

        protected override void Dispose()
        {
            
        }

        public override void Refresh()
        {
            
        }
    }
}";
            
        public const string EXAMPLE_CONTENT = @"using KDebugger.Core;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs.{ModuleName}.Examples
{
    internal sealed class {Tab}Example : KExample
    {
        public override void Setup()
        {
            
        }
        
        public override void Dispose()
        {
            
        }
    }
}";
    }
}