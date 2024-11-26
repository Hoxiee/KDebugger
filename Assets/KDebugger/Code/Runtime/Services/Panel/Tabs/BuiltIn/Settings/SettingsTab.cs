using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using KDebugger.Core;
using KDebugger.Core.Providers;
using KDebugger.Tabs.Settings;
using KDebugger.Services.Panel.Tabs;
using KDebugger.Services.VisualParameters.Parameters;
using KDebugger.Services.VisualParameters.Parameters.Impl.WithDataBinding;
using KDebugger.Tabs.Settings.Views.Main;
using NiGames.Essentials;
using TMPro;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs.Settings
{
    public sealed class SettingsTab : DebugTab
    {
        public override string ModuleName => "kdebugger";
        
        public TabAPI API { get; private set; }
        
        [Title("Views")]
        [SerializeField] private SettingsTabMainView _mainView;

        protected override void OnSetup(TabController controller)
        {
            API = new TabAPI(this);
        }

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
        }

        internal override void OnTick()
        {
            // TODO: Debug...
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
            
            public readonly VisualParameters Parameters;
            
            public TabAPI(SettingsTab tab)
            {
                TabInstance = tab;
                
                Parameters = new VisualParameters(TabInstance._mainView);
            }
            
            // API methods here.
            
            public void ExpandGroup(string group)
            {
                TabInstance._mainView.GetOrCreateGroup(group).GroupCollapse.Expand();
            }
            
            public void CollapseGroup(string group)
            {
                TabInstance._mainView.GetOrCreateGroup(group).GroupCollapse.Collapse();
            }
            
            public VisualParameter<T> GetEntry<T>(string group, string parameter)
            {
                var g = TabInstance._mainView.GetGroup(group);
                
                return g.Entries.TryGetValue(parameter.ToLower(), out var p) 
                    ? (VisualParameter<T>)p 
                    : null;
            }
            
            [PublicAPI]
            public readonly struct VisualParameters
            {
                private readonly SettingsTabMainView _mainView;

                internal VisualParameters(SettingsTabMainView mainView)
                {
                    _mainView = mainView;
                }
                
                public (bool IsSuccess, VisualParameter<T> Parameter) Add<T>(string group, string title,
                    PropertyProvider property)
                {
                    return _mainView.AddVisualParameter<T>(group, title, property);
                }

                public (bool IsSuccess, VisualParameter<T> Parameter) Add<T>(string group, string title,
                    Func<T> getter, Action<T> setter)
                {
                    var property = PropertyProvider.FromLambda(getter, setter);
                    
                    return _mainView.AddVisualParameter<T>(group, title, property);
                }

                public (bool IsSuccess, VisualParameter<TParam> Parameter) Add<TParam>(
                    string group, string title,
                    object target, string memberName)
                {
                    var property = PropertyProvider.FromField(target, memberName);

                    return _mainView.AddVisualParameter<TParam>(group, title, property);
                }

                public (bool IsSuccess, VisualParameter<TParam> Parameter) Add<TParam, TParamValue>(
                    string group, string title,
                    Func<TParamValue> getter, Action<TParamValue> setter)
                {
                    var property = PropertyProvider.FromLambda(getter, setter);

                    return _mainView.AddVisualParameter<TParam>(group, title, property);
                }

                public (bool IsSuccess, TSpecificParam Parameter) AddSpecific<TSpecificParam, TParam>(
                    string group, string title,
                    Func<TParam> getter, Action<TParam> setter, 
                    Action<TSpecificParam> preInitializer = null, Action<TSpecificParam> postInitializer = null)
                    where TSpecificParam : VisualParameter<TParam>
                {
                    var property = PropertyProvider.FromLambda(getter, setter);

                    return _mainView.AddSpecificVisualParameter<TSpecificParam, TParam>(group, title, preInitializer, postInitializer, property);
                }

                public (bool IsSuccess, TSpecificParam Parameter) AddSpecific<TSpecificParam, TParam, TParamValue>(
                    string group, string title,
                    Func<TParamValue> getter, Action<TParamValue> setter, 
                    Action<TSpecificParam> preInitializer = null, Action<TSpecificParam> postInitializer = null)
                    where TSpecificParam : VisualParameter<TParam>
                {
                    var property = PropertyProvider.FromLambda(getter, setter);

                    return _mainView.AddSpecificVisualParameter<TSpecificParam, TParam>(group, title, preInitializer, postInitializer, property);
                }

                public TitleVisualParameter AddTitle(string group, string text, TextAlignmentOptions? alignment = null, FontStyles? fontStyle = null)
                {
                    return _mainView.AddTitle(group, text, alignment, fontStyle);
                }
                
                public (bool IsSuccess, VisualParameter<double> Parameter) AddNumber<TNumber>(string group, string title,
                    Func<TNumber> getter, Action<TNumber> setter, TNumber? min = null, TNumber? max = null)
                    where TNumber : struct, IComparable, IComparable<TNumber>, IEquatable<TNumber>
                {
                    var property = PropertyProvider.FromLambda(getter, setter);

                    return _mainView.AddSpecificVisualParameter<NumberVisualParameter, double>(group, title, null,
                        parameter =>
                        {
                            if (min.HasValue && max.HasValue)
                            {
                                parameter.SetRange(Convert.ToDouble(min.Value), Convert.ToDouble(max.Value));
                            }

                            if (min.HasValue)
                            {
                                parameter.SetRangeMin(Convert.ToDouble(min.Value));
                            }

                            if (max.HasValue)
                            {
                                parameter.SetRangeMax(Convert.ToDouble(max.Value));
                            }
                        }, property);
                }
                
                public (bool IsSuccess, VisualParameter<Enum> Parameter) AddEnum<TEnum>(string group, string title,
                    Func<TEnum> getter, Action<TEnum> setter)
                    where TEnum : Enum
                {
                    var property = PropertyProvider.FromLambda(getter, setter);

                    return _mainView.AddVisualParameter<Enum>(group, title, property);
                }
                
                public (bool IsSuccess, DropdownVisualParameter Parameter) AddDropdown(string group, string title,
                    Func<string> getter, Action<string> setter, IEnumerable<string> values)
                {
                    var property = PropertyProvider.FromLambda(getter, setter);

                    return _mainView.AddSpecificVisualParameter<DropdownVisualParameter, string>(group, title, parameter =>
                    {
                        parameter.SetSource(values);
                    }, null, property);
                }
                
                public (bool IsSuccess, DropdownVisualParameter Parameter) AddDropdown(string group, string title,
                    Func<string> getter, Action<string> setter, Func<IEnumerable<string>> values, bool updateSourceEveryTime = false)
                {
                    var property = PropertyProvider.FromLambda(getter, setter);

                    return _mainView.AddSpecificVisualParameter<DropdownVisualParameter, string>(group, title, parameter =>
                    {
                        if (updateSourceEveryTime)
                        {
                            parameter.SetSourceGetter(values);
                        }
                        else
                        {
                            parameter.SetSource(values?.Invoke());
                        }
                    }, null, property);
                }

                public (bool IsSuccess, ActionVisualParameter Parameter) AddAction(string group, string title, Action action)
                {
                    return _mainView.AddAction(group, title, action);
                }
            }
        }
    }
}

public sealed partial class DebugTabsContainer
{
    private SettingsTab.TabAPI _settings;
    
    public SettingsTab.TabAPI Settings => !_settings.TabInstance
        ? _settings = Tabs.Has<SettingsTab>()
            ? Tabs.Get<SettingsTab>().API
            : default
        : _settings;
}