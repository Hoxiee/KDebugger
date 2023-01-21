using System;
using System.Collections.Generic;
using KDebugger.Packages.KDebugger.ControlBar.Tabs.Settings.View.Settings.UI;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using UnityEngine;

namespace KDebugger.Packages.KDebugger.ControlBar.Tabs.Settings.View.Settings
{
    [DisallowMultipleComponent]
    public sealed class KSettingsViewer : KMonoBehaviour
    {
        [SerializeField] private RectTransform _container;

        [Header("Prefabs")]
        [SerializeField] private RectTransform _parameterFieldPrefab;
        [SerializeField] private KSettingsGroup _parameterGroupPrefab;
        
        private readonly Dictionary<string, KSettingsGroup> _groups = new Dictionary<string, KSettingsGroup>();

        private void Awake()
        {
            // AddDefaultParameters();
        }
        
        internal bool TryGetGroup(out KSettingsGroup group, string groupName)
        {
            group = GetGroup(groupName);

            return group;
        }

        internal KSettingsGroup GetGroup(string groupName)
        {
            groupName = groupName.ToLower();

            return _groups.ContainsKey(groupName) 
                ? _groups[groupName] 
                : null;
        }

        public void ShowGroup(string groupName)
        {
            if (TryGetGroup(out var group, groupName))
            {
                group.gameObject.SetActive(true);
            }
        }

        public void HideGroup(string groupName)
        {
            if (TryGetGroup(out var group, groupName))
            {
                group.gameObject.SetActive(false);
            }
        }

        public void RemoveGroup(string groupName)
        {
            if (TryGetGroup(out var group, groupName))
            {
                foreach (var param in group.Parameters)
                {
                    // RemoveParameter(param);
                }
            }
        }

        public KParameterBase AddParameter<T>(string parameterName, string groupName, Func<T> getter, Action<T> setter)
        {
            _parameterGroupPrefab.Setup(groupName);
            
            return null;
        }

        private void AddDefaultParameters()
        {
            const string groupUnity = "Unity";
            const string groupKDebugger = "KDebugger";

            AddParameter("Time scale", groupUnity, () => Time.timeScale, v => Time.timeScale = v);
        }
        
        // private KSettingsGroup CreateGroup(string title)
        // {
        //     if (_groups.ContainsKey(title.ToLower())) return null;
        //
        //     var group = Instantiate(_cmdGroupPrefab, _cmdGroupContainer, false);
        //
        //     group.Setup(title);
        //     group.name = title.ToUpper();
        //
        //     _groups.Add(title.ToLower(), group);
        //
        //     return _groups[title.ToLower()];
        // }
    }
}