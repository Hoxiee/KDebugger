using System;
using System.Collections.Generic;
using KDebugger.Core.Components;
using KDebugger.Core.ServiceLocator;
using KDebugger.Providers;
using KDebugger.Services.Settings;
using KDebugger.Services.VisualParameters;
using KDebugger.Services.VisualParameters.Parameters;
using KDebugger.Services.VisualParameters.Parameters.Base;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.Panel.Tabs.Settings.Views.Main.UI
{
    [DisallowMultipleComponent]
    internal sealed class SettingsElementGroup : DebugBehaviour
    {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private GroupCollapse _groupCollapse;
        [SerializeField] private RectTransform _content;

        private readonly Dictionary<string, VisualParameterBase> _entries = new Dictionary<string, VisualParameterBase>();
        
        public IReadOnlyDictionary<string, VisualParameterBase> Entries => _entries;

        [Resolve] private KSettings _settings;
        [Resolve] private VisualParameterHolder _visualParameters;
        
        public void Setup(string title, bool collapse = false)
        {
            _titleText.SetText(title);

            _groupCollapse.ToggleCollapsing(collapse);
        }
        
        public (bool, VisualParameterBase<T>) AddVisualParameter<T>(string title, PropertyProvider property)
        {
            if (!_visualParameters.TryGetParameter<T>(out var paramPrefab))
            {
                return (false, null);
            }
            
            if (_entries.ContainsKey(title.ToLower()))
            {
                return (false, null);
            }
            
            var paramInstance = Instantiate(paramPrefab, _content);
            
            paramInstance.Setup(property, false, title);
            
            _entries.Add(title.ToLower(), paramInstance);
            
            return (true, paramInstance);
        }

        public (bool IsSuccess, TParam Parameter) AddSpecificVisualParameter<TParam, TParamValue>(string title, 
            Action<TParam> initializer, PropertyProvider property)
            where TParam : VisualParameterBase<TParamValue>
        {
            title = title.ToLower();
            
            if (!_visualParameters.TryGetSpecificParameter<TParam>(out var paramPrefab))
            {
                return (false, null);
            }
            
            if (_entries.ContainsKey(title))
            {
                return (false, null);
            }
            
            var paramInstance = Instantiate(paramPrefab, _content);
            
            initializer?.Invoke(paramInstance);
            
            paramInstance.Setup(property, false, title);
            
            _entries.Add(title, paramInstance);
            
            return (true, paramInstance);
        }
    }
}