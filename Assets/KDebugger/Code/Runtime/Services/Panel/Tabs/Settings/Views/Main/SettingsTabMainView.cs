using System;
using System.Collections.Generic;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.TriInspector;
using KDebugger.Providers;
using KDebugger.Services.Panel.Tabs.Settings.BuiltIn;
using KDebugger.Services.Panel.Tabs.Settings.Views.Main.UI;
using KDebugger.Services.Settings;
using KDebugger.Services.Styling;
using KDebugger.Services.Tabs;
using KDebugger.Services.VisualParameters.Parameters;
using KDebugger.Services.VisualParameters.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.Panel.Tabs.Settings.Views.Main
{
    [DeclareFoldoutGroup("Prefabs", Expanded = true)]
    [DeclareFoldoutGroup("Components", Expanded = true)]
    internal sealed class SettingsTabMainView : DebugTabView<SettingsTab>
    {
        [GroupNext("Prefabs")]
        [SerializeField] private SettingsElementGroup _groupPrefab;
        
        [GroupNext("Components")]
        [SerializeField] private RectTransform _groupContainer;

        private readonly Dictionary<string, SettingsElementGroup> _groups = new Dictionary<string, SettingsElementGroup>();
        
        public IReadOnlyDictionary<string, SettingsElementGroup> Groups => _groups;

        [Resolve] private KSettings _settings; 
        
        protected override void OnSetup()
        {
            if (_settings.Other.EnabledSettingGroups != KSettings.OtherSettings.SettingGroups.None)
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
        
        public (bool IsSuccess, VisualParameterBase<T> Parameter) AddVisualParameter<T>(string groupName, string title, 
            PropertyProvider property)
        {
            var group = GetOrCreateGroup(groupName.ToLower());
            
            return group.AddVisualParameter<T>(title, property);
        }
        
        public (bool IsSuccess, TParam Parameter) AddSpecificVisualParameter<TParam, TParamValue>(string groupName, string title, 
            Action<TParam> preInitializer, Action<TParam> postInitializer, PropertyProvider property) 
            where TParam : VisualParameterBase<TParamValue>
        {
            var group = GetOrCreateGroup(groupName.ToLower());
            
            return group.AddSpecificVisualParameter<TParam, TParamValue>(title, preInitializer, postInitializer, property);
        }
        
        public TitleVisualParameter AddTitle(string groupName, string text, TextAlignmentOptions? alignment = null, FontStyles? fontStyle = null)
        {
            var group = GetOrCreateGroup(groupName.ToLower());
            
            return group.AddTitleVisualParameter(text, alignment, fontStyle);
        }
        
        public SettingsElementGroup GetOrCreateGroup(string groupName, bool collapse = false)
        {
            var groupNameLower = groupName.ToLower();
            
            if (!_groups.ContainsKey(groupNameLower))
            {
                var group = Instantiate(_groupPrefab, _groupContainer);
                
                group.Setup(groupName, collapse);
                
                _groups.Add(groupNameLower, group);
            }
            
            return _groups[groupNameLower];
        }

        private void InstallBuiltInParameterGroups()
        {
            if ((_settings.Other.EnabledSettingGroups & KSettings.OtherSettings.SettingGroups.KDebugger) != 0)
            {
                KDebuggerSettings.Install(Tab.API, KDebug.Services.Resolve<ThemeDatabase>());
            }
            
            if ((_settings.Other.EnabledSettingGroups & KSettings.OtherSettings.SettingGroups.Application) != 0)
            {
                UnitySettings.Install_Application(Tab.API);
            }
            
            if ((_settings.Other.EnabledSettingGroups & KSettings.OtherSettings.SettingGroups.Screen) != 0)
            {
                UnitySettings.Install_Screen(Tab.API);
            }
            
            if ((_settings.Other.EnabledSettingGroups & KSettings.OtherSettings.SettingGroups.Audio) != 0)
            {
                UnitySettings.Install_Audio(Tab.API);
            }
            
            if ((_settings.Other.EnabledSettingGroups & KSettings.OtherSettings.SettingGroups.Quality) != 0)
            {
                UnitySettings.Install_Quality(Tab.API);
            }
            
            if ((_settings.Other.EnabledSettingGroups & KSettings.OtherSettings.SettingGroups.Physics) != 0)
            {
                UnitySettings.Install_Physics(Tab.API);
            }
        }
    }
}