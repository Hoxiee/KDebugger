using System;
using System.Collections.Generic;
using KDebugger.Core.Components;
using KDebugger.Core.Providers;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Logger;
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
        
        public GroupCollapse GroupCollapse => _groupCollapse;

        private readonly Dictionary<string, VisualParameterBase> _entries = new Dictionary<string, VisualParameterBase>();
        private readonly List<Action> _refreshEntries = new List<Action>();
        
        public IReadOnlyDictionary<string, VisualParameterBase> Entries => _entries;
        
        [Resolve] private KSettings _settings;
        [Resolve] private IDebugLogger _logger;
        [Resolve] private VisualParameterHolder _visualParameters;
        
        public void Setup(string title, bool collapse = false)
        {
            name = string.Format("[Group] {0}", title);
            
            _titleText.SetText(title);
            
            _groupCollapse.ToggleCollapsing(collapse);
        }

        public void RefreshEntriesFromSetter()
        {
            foreach (var entry in _refreshEntries)
            {
                entry.Invoke();
            }
        }
        
        public (bool IsSuccess, VisualParameterBase<T> Parameter) AddVisualParameter<T>(string title, PropertyProvider property)
        {
            if (!_visualParameters.TryGetParameter<T>(out var paramPrefab))
            {
                _logger.LogWarning(string.Format(
                    "<color=#{0}>[SETTINGS]</color> ({1}) Parameter with type \"{2}\" was not found.",
                    ColorUtility.ToHtmlStringRGB(_logger.PrefixColor), title, typeof(T).Name));
                
                return (false, null);
            }
            
            if (_entries.ContainsKey(title.ToLower()))
            {
                _logger.LogWarning(string.Format(
                    "<color=#{0}>[SETTINGS]</color> ({1}) Parameter by that name already exists.",
                    ColorUtility.ToHtmlStringRGB(_logger.PrefixColor), title));
                
                return (false, null);
            }
            
            var paramInstance = Instantiate(paramPrefab, _content);
            
            try
            {
                paramInstance.Setup(property, false, title);
            }
            catch (Exception e)
            {
                Destroy(paramInstance.gameObject);
                
                _logger.LogError(string.Format(
                    "<color=#{0}>[SETTINGS]</color> ({1}) Failed to add a parameter due to an error. Exception message:\n{2}",
                    ColorUtility.ToHtmlStringRGB(_logger.PrefixColor), title, e));
                
                return (false, null);
            }

            paramInstance.name = string.Format("{0} [{1}]", title, typeof(T).Name);
            
            _entries.Add(title.ToLower(), paramInstance);
            _refreshEntries.Add(() => paramInstance.RefreshFromSetter());
            
            return (true, paramInstance);
        }

        public (bool IsSuccess, TParam Parameter) AddSpecificVisualParameter<TParam, TParamValue>(string title, 
            Action<TParam> preInitializer, Action<TParam> postInitializer, PropertyProvider property)
            where TParam : VisualParameterBase<TParamValue>
        {
            if (!_visualParameters.TryGetSpecificParameter<TParam>(out var paramPrefab))
            {
                _logger.LogWarning(string.Format(
                    "<color=#{0}>[SETTINGS]</color> ({1}) Parameter with type \"{2}:{3}\" was not found.",
                    ColorUtility.ToHtmlStringRGB(_logger.PrefixColor), title, typeof(TParam).Name, typeof(TParamValue).Name));
                
                return (false, null);
            }
            
            if (_entries.ContainsKey(title.ToLower()))
            {
                _logger.LogWarning(string.Format(
                    "<color=#{0}>[SETTINGS]</color> ({1}) Parameter by that name already exists.",
                    ColorUtility.ToHtmlStringRGB(_logger.PrefixColor), title));
                
                return (false, null);
            }
            
            var paramInstance = Instantiate(paramPrefab, _content);

            try
            {
                preInitializer?.Invoke(paramInstance);
            
                paramInstance.Setup(property, false, title);
            
                postInitializer?.Invoke(paramInstance);
            }
            catch (Exception e)
            {
                Destroy(paramInstance.gameObject);
                
                _logger.LogError(string.Format(
                    "<color=#{0}>[SETTINGS]</color> ({1}) Failed to add a parameter due to an error. Exception message:\n{2}",
                    ColorUtility.ToHtmlStringRGB(_logger.PrefixColor), title, e));

                return (false, null);
            }
            
            paramInstance.name = string.Format("{0} [{1} ({2})]", title, typeof(TParam).Name, typeof(TParamValue).Name);
            
            _entries.Add(title.ToLower(), paramInstance);
            
            return (true, paramInstance);
        }

        public TitleVisualParameter AddTitleVisualParameter(string text, TextAlignmentOptions? alignment = null, FontStyles? fontStyle = null)
        {
            var paramPrefab = _visualParameters.TitleParameter;

            if (!paramPrefab) return null;
            
            var paramInstance = Instantiate(paramPrefab, _content);
            
            paramInstance.SetLabel(text);
            paramInstance.Configure(alignment, fontStyle);
            
            return paramInstance;
        }
    }
}