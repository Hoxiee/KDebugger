using System;
using System.Collections.Generic;
using KDebugger.Core;
using KDebugger.Core.Components;
using KDebugger.Core.Providers;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Settings;
using KDebugger.Services.VisualParameters;
using KDebugger.Services.VisualParameters.Parameters;
using KDebugger.Services.VisualParameters.Parameters.Impl.WithDataBinding;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;

namespace KDebugger.Tabs.Settings.Views.Main.UI
{
    [DisallowMultipleComponent]
    internal sealed class SettingsElementGroup : DebugBehaviour
    {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private GroupCollapse _groupCollapse;
        [SerializeField] private RectTransform _content;
        
        public GroupCollapse GroupCollapse => _groupCollapse;

        private readonly Dictionary<string, VisualParameter> _entries = new Dictionary<string, VisualParameter>();
        private readonly List<Action> _refreshEntries = new List<Action>();
        
        public IReadOnlyDictionary<string, VisualParameter> Entries => _entries;
        
        [Resolve] private KSettings _settings;
        [Resolve] private VisualParameterHolder _visualParameters;
        
        public void Setup(string title, bool collapse = false)
        {
            this.EnsureServicesWithAttributes();
            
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
        
        public (bool IsSuccess, VisualParameter<T> Parameter) AddVisualParameter<T>(string title, 
            PropertyProvider property)
        {
            if (!_visualParameters.TryGetParameter<T>(out var paramPrefab))
            {
                KDebug.LogWarning($"({title}) Parameter with type \"{typeof(T).Name}\" was not found.", 
                    "Tab", "Settings");
                
                return (false, null);
            }
            
            if (_entries.ContainsKey(title.ToLower()))
            {
                KDebug.LogWarning($"({title}) Parameter by that name already exists.", "Tab", "Settings");
                
                return (false, null);
            }
            
            var paramObj = Instantiate(paramPrefab, _content);
            
            try
            {
                paramObj.Setup(property, false, title);
            }
            catch (Exception e)
            {
                Destroy(paramObj.gameObject);
                
                KDebug.LogError($"({title}) Failed to add a parameter due to an error. Exception message:\n{e}", 
                    "Tab", "Settings");
                
                return (false, null);
            }

            paramObj.name = $"{title} [{typeof(T).Name}]";
            
            _entries.Add(title.ToLower(), paramObj);
            _refreshEntries.Add(() => paramObj.RefreshFromGetter());
            
            return (true, paramObj);
        }

        public (bool IsSuccess, TParam Parameter) AddSpecificVisualParameter<TParam, TParamValue>(string title, 
            Action<TParam> preInitializer, Action<TParam> postInitializer, PropertyProvider property)
            where TParam : VisualParameter<TParamValue>
        {
            if (!_visualParameters.TryGetSpecificParameter<TParam>(out var paramPrefab))
            {
                KDebug.LogWarning(
                    $"({title}) Parameter with type \"{typeof(TParam).Name}:{typeof(TParamValue).Name}\" was not found.", 
                    "Tab", "Settings");
                
                return (false, null);
            }
            
            if (_entries.ContainsKey(title.ToLower()))
            {
                KDebug.LogWarning($"({title}) Parameter by that name already exists.", "Tab", "Settings");
                
                return (false, null);
            }
            
            var paramObj = Instantiate(paramPrefab, _content);

            try
            {
                preInitializer?.Invoke(paramObj);
            
                paramObj.Setup(property, false, title, false);
            
                postInitializer?.Invoke(paramObj);
            }
            catch (Exception e)
            {
                Destroy(paramObj.gameObject);
                
                KDebug.LogError($"({title}) Failed to add a parameter due to an error. Exception message:\n{e}", 
                    "Tab", "Settings");

                return (false, null);
            }
            
            paramObj.name = $"{title} [{typeof(TParam).Name} ({typeof(TParamValue).Name})]";
            
            _entries.Add(title.ToLower(), paramObj);
            
            return (true, paramObj);
        }

        public (bool IsSuccess, ActionVisualParameter Parameter) AddActionVisualParameter(string title, Action action)
        {
            if (!_visualParameters.TryGetSpecificParameter<ActionVisualParameter>(out var paramPrefab)) return (false, null);

            var paramObj = Instantiate(paramPrefab, _content);
            
            paramObj.Setup(action, null, title);

            return (true, paramObj);
        }
        
        public TitleVisualParameter AddTitleVisualParameter(string text, TextAlignmentOptions? alignment = null, 
            FontStyles? fontStyle = null)
        {
            var paramPrefab = _visualParameters.TitleParameter;

            if (!paramPrefab) return null;
            
            var paramObj = Instantiate(paramPrefab, _content);
            
            paramObj.SetLabel(text);
            paramObj.Configure(alignment, fontStyle);
            
            return paramObj;
        }
    }
}