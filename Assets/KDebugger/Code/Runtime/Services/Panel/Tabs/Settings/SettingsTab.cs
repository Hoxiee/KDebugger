using System;
using JetBrains.Annotations;
using KDebugger.Plugins.TriInspector;
using KDebugger.Providers;
using KDebugger.Services.Panel.Tabs.Settings;
using KDebugger.Services.Panel.Tabs.Settings.Views.Main;
using KDebugger.Services.Tabs;
using KDebugger.Services.VisualParameters.Parameters.Base;
using UnityEngine;

namespace KDebugger.Services.Panel.Tabs.Settings
{
    [DeclareFoldoutGroup("Views", Expanded = true)]
    public sealed class SettingsTab : DebugTab
    {
        public TabAPI API { get; private set; }
        
        [GroupNext("Views")]
        [SerializeField] private SettingsTabMainView _mainView;
        
        protected override void OnPreSetup(TabController controller)
        {
            API = new TabAPI(this);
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

        internal override void OnTick()
        {
            base.OnTick();

            if (Input.GetKeyDown(KeyCode.T))
            {
                Application.targetFrameRate += 1;
            } 
            else if (Input.GetKeyDown(KeyCode.Y))
            {
                Application.targetFrameRate -= 1;
            }
        }

        [PublicAPI]
        public readonly struct TabAPI
        {
            internal readonly SettingsTab TabInstance;
            
            public TabAPI(SettingsTab tab)
            {
                TabInstance = tab;
            }
            
            // API methods here.
            
            public (bool IsSuccess, VisualParameterBase<T> Parameter) AddVisualParameter<T>(string group, string title, 
                PropertyProvider property)
            {
                return TabInstance._mainView.AddVisualParameter<T>(group, title, property);
            }
            
            public (bool IsSuccess, VisualParameterBase<T> Parameter) AddVisualParameter<T>(string group, string title, 
                Func<T> getter, Action<T> setter)
            {
                var property = PropertyProvider.FromLambda(getter, setter);
                
                return TabInstance._mainView.AddVisualParameter<T>(group, title, property);
            }
            
            public (bool IsSuccess, VisualParameterBase<T> Parameter) AddVisualParameter<T>(string group, string title, 
                object target, string memberName)
            {
                var property = PropertyProvider.FromField(target, memberName);
                
                return TabInstance._mainView.AddVisualParameter<T>(group, title, property);
            }
            
            public (bool IsSuccess, VisualParameterBase<TParam> Parameter) AddVisualParameter<T, TParam>(string group, string title, 
                Func<T> getter, Action<T> setter)
            {
                var property = PropertyProvider.FromLambda(getter, setter);
                
                return TabInstance._mainView.AddVisualParameter<TParam>(group, title, property);
            }
            
            public (bool IsSuccess, TParam Parameter) AddSpecificVisualParameter<TParam, TParamValue>(string group, string title, 
                Func<TParamValue> getter, Action<TParamValue> setter, Action<TParam> initializer = null)
                where TParam : VisualParameterBase<TParamValue>
            {
                var property = PropertyProvider.FromLambda(getter, setter);
                
                return TabInstance._mainView.AddSpecificVisualParameter<TParam, TParamValue>(group, title, initializer, property);
            }
        }
    }
}

public sealed partial class DebugToolsContainer
{
    private SettingsTab.TabAPI _settings;
    
    public SettingsTab.TabAPI Settings => !_settings.TabInstance
        ? _settings = Tabs.Has<SettingsTab>()
            ? Tabs.Get<SettingsTab>().API
            : default
        : _settings;
}