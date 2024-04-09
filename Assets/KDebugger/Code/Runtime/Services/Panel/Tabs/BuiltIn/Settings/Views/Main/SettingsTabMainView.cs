using System;
using System.Collections.Generic;
using KDebugger.Core;
using KDebugger.Core.Providers;
using KDebugger.Services.Settings;
using KDebugger.Services.Panel.Tabs;
using KDebugger.Services.VisualParameters.Parameters;
using KDebugger.Services.VisualParameters.Parameters.Impl.WithDataBinding;
using KDebugger.Tabs.Settings.BuiltIn;
using KDebugger.Tabs.Settings.Views.Main.UI;
using TMPro;
using UnityEngine;

namespace KDebugger.Tabs.Settings.Views.Main
{
    internal sealed class SettingsTabMainView : DebugTabView<SettingsTab>
    {
        [Header("Prefabs")]
        [SerializeField] private SettingsElementGroup _groupPrefab;
        
        [Header("Components")]
        [SerializeField] private RectTransform _groupContainer;

        private readonly Dictionary<string, SettingsElementGroup> _groups = new Dictionary<string, SettingsElementGroup>();
        
        public IReadOnlyDictionary<string, SettingsElementGroup> Groups => _groups;

        [Resolve] private KSettings _settings;
        
        protected override void OnSetup()
        {
            if (_settings.Features.Configs.EnabledSettingGroups != KSettings.FeatureSettings.Config.SettingGroups.None)
            {
                InstallBuiltInParameterGroups();
            }
        }
        
        protected override void Dispose()
        {
            
        }
        
        public override void Refresh()
        {
            foreach (var group in _groups.Values)
            {
                group.RefreshEntriesFromSetter();
            }
        }
        
        public (bool IsSuccess, VisualParameter<T> Parameter) AddVisualParameter<T>(string groupName, string title, 
            PropertyProvider property)
        {
            var group = GetOrCreateGroup(groupName.ToLower());

            return group.AddVisualParameter<T>(title, property);
        }
        
        public (bool IsSuccess, TParam Parameter) AddSpecificVisualParameter<TParam, TParamValue>(string groupName, string title, 
            Action<TParam> preInitializer, Action<TParam> postInitializer, PropertyProvider property) 
            where TParam : VisualParameter<TParamValue>
        {
            var group = GetOrCreateGroup(groupName.ToLower());

            return group.AddSpecificVisualParameter<TParam, TParamValue>(title, preInitializer, postInitializer, property);
        }

        public (bool IsSuccess, ActionVisualParameter Parameter) AddAction(string groupName, string text, Action action)
        {
            var group = GetOrCreateGroup(groupName.ToLower());
            
            return group.AddActionVisualParameter(text, action);
        }

        public TitleVisualParameter AddTitle(string groupName, string text, TextAlignmentOptions? alignment = null, FontStyles? fontStyle = null)
        {
            var group = GetOrCreateGroup(groupName.ToLower());
            
            return group.AddTitleVisualParameter(text, alignment, fontStyle);
        }

        public SettingsElementGroup GetOrCreateGroup(string groupName, bool collapse = false)
        {
            var groupNameLower = groupName.ToLower();

            if (!_groups.TryGetValue(groupNameLower, out var group))
            {
                group = Instantiate(_groupPrefab, _groupContainer);
                
                group.Setup(groupName, collapse);
                
                _groups.Add(groupNameLower, group);
            }

            return group;
        }

        public SettingsElementGroup GetGroup(string groupName)
        {
            return _groups.TryGetValue(groupName.ToLower(), out var group) ? group : null;
        }

        private void InstallBuiltInParameterGroups()
        {
            #region Game Settings

            if ((_settings.Features.Configs.EnabledSettingGroups & KSettings.FeatureSettings.Config.SettingGroups.Features) != 0)
            {
                GameSettings.Install_Features(Tab.API);
            }

            #endregion
            
            #region Unity Settings

            if ((_settings.Features.Configs.EnabledSettingGroups & KSettings.FeatureSettings.Config.SettingGroups.Application) != 0)
            {
                UnitySettings.Install_Application(Tab.API);
            }
            
            if ((_settings.Features.Configs.EnabledSettingGroups & KSettings.FeatureSettings.Config.SettingGroups.Screen) != 0)
            {
                UnitySettings.Install_Screen(Tab.API);
            }
            
            if ((_settings.Features.Configs.EnabledSettingGroups & KSettings.FeatureSettings.Config.SettingGroups.Audio) != 0)
            {
                UnitySettings.Install_Audio(Tab.API);
            }
            
            if ((_settings.Features.Configs.EnabledSettingGroups & KSettings.FeatureSettings.Config.SettingGroups.Quality) != 0)
            {
                UnitySettings.Install_Quality(Tab.API);
            }
            
            if ((_settings.Features.Configs.EnabledSettingGroups & KSettings.FeatureSettings.Config.SettingGroups.Physics) != 0)
            {
                UnitySettings.Install_Physics(Tab.API);
            }
            
            #endregion

            #region KDebugger Settings
            
            if ((_settings.Features.Configs.EnabledSettingGroups & KSettings.FeatureSettings.Config.SettingGroups.KDebugger) != 0)
            {
                KDebuggerSettings.Install(Tab.API, _settings, KBootSettings.ThemeDatabase);
            }
            
            #endregion
        }
    }
}