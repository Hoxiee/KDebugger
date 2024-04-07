using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using KDebugger.Editor.Helpers.Extensions;
using UnityEditor;
using UnityEngine.UIElements;

namespace KDebugger.Editor.UI
{
    public class TabView
    {
        public const string TAB_CLICKABLE_CLASS = "tab__clickable";
        
        public Dictionary<string, TabPair> Tabs { get; private set; } = new Dictionary<string, TabPair>();
        
        public VisualElement TabButtonsContainer { get; private set; }
        public VisualElement TabContentContainer { get; private set; }

        public string SelectedTab => Tabs
            .FirstOrDefault(t => t.Value.Content.style.display.value == DisplayStyle.Flex).Key;

        private readonly string _saveStateKey;
        private string _savedStateInPrefs;
        
        private string SavedStateInPrefs
        {
            get => _savedStateInPrefs ??= EditorPrefs.GetString(_saveStateKey, null);
            set
            {
                if (string.IsNullOrEmpty(_saveStateKey)) return;
                
                EditorPrefs.SetString(_saveStateKey, value);

                _savedStateInPrefs = value;
            }
        }

        public TabView(VisualElement buttonsContainer, VisualElement contentContainer, string saveStateKey = null)
        {
            TabButtonsContainer = buttonsContainer;
            TabContentContainer = contentContainer;
            
            _saveStateKey = saveStateKey;
        }

        public TabView Init()
        {
            foreach (var child in TabContentContainer.Children())
            {
                child.SetDisplay(false);
            }
            
            TabButtonsContainer.Query(className: TAB_CLICKABLE_CLASS).ForEach(tabButton =>
            {
                var content = TabContentContainer.Q(tabButton.name);
                
                if (content == null)
                {
                    tabButton.SetEnabled(false);
                    
                    return;
                }
                
                tabButton.RegisterCallback<ClickEvent>(_ => SelectTab(tabButton));

                Tabs.Add(tabButton.name, new TabPair(tabButton.name, tabButton, content));
            });

            SelectTab(string.IsNullOrEmpty(_saveStateKey) || string.IsNullOrEmpty(SavedStateInPrefs) || !Tabs.ContainsKey(SavedStateInPrefs)
                ? Tabs.Keys.FirstOrDefault()
                : SavedStateInPrefs);
            
            return this;
        }
        
        public void AddTab(string tabName)
        {
            if (TabButtonsContainer == null || TabContentContainer == null) return;
            if (Tabs.ContainsKey(tabName)) return;
            
            var pair = new TabPair(tabName);
            
            TabButtonsContainer.Add(pair.Button);
            TabContentContainer.Add(pair.Content);
            
            Tabs.Add(tabName, pair);
        }
        
        [MethodImpl(256)]
        public TabPair GetTab(string tabName)
        {
            return Tabs.TryGetValue(tabName, out var tabPair) ? tabPair : null;
        }
        
        [MethodImpl(256)]
        public void SelectTab(VisualElement tab)
        {
            SelectTab(tab.name);
        }

        [MethodImpl(256)]
        public void SelectTab(TabPair tab)
        {
            SelectTab(tab.Content.name);
        }
        
        public void SelectTab(string tabName)
        {
            if (!Tabs.TryGetValue(tabName, out var tabPair)) return;

            foreach (var pair in Tabs.Values)
            {
                var isThisTab = pair.Button == tabPair.Button;
                
                if (isThisTab)
                {
                    pair.Button.AddToClassList("tab__selected");
                    pair.Button.RemoveFromClassList("tab__clickable");
                }
                else
                {
                    pair.Button.RemoveFromClassList("tab__selected");
                    pair.Button.AddToClassList("tab__clickable");
                }
                
                pair.Content.SetDisplay(isThisTab);
                pair.InvokeOnSelect();
            }

            SavedStateInPrefs = tabName;
        }
        
        public class TabPair
        {
            public readonly string Name;
            public readonly VisualElement Button;
            public VisualElement Content;

            public event Action OnSelect;
            
            public TabPair(string name)
            {
                Name = name;
                Button = new VisualElement { name = name };
                Content = new VisualElement { name = name };
            }
            
            public TabPair(string name, VisualElement tab, VisualElement content)
            {
                Name = name;
                Button = tab;
                Content = content;
                
                Button.name = name;
                Content.name = name;
            }
            
            public VisualElement Q(string name = null, string className = null)
            {
                return Content.Q(name, className);
            }
        
            public T Q<T>(string name = null, string className = null) where T : VisualElement
            {
                return Content.Q<T>(name, className);
            }

            protected internal void InvokeOnSelect()
            {
                OnSelect?.Invoke();
            }
        }
    }
    
    public class TabDictionary : Dictionary<VisualElement, VisualElement>
    {
        public VisualElement GetTabByKey(string key)
        {
            return Keys.FirstOrDefault(t => t.name == key);
        }
            
        public VisualElement GetTabContentByKey(string key)
        {
            return this.FirstOrDefault(t => t.Key.name == key).Value;
        }
        
        public void SelectTab(VisualElement tab)
        {
            foreach (var kvp in this)
            {
                var isThisTab = kvp.Key == tab;
                
                if (isThisTab)
                {
                    kvp.Key.AddToClassList("tab__selected");
                    kvp.Key.RemoveFromClassList("tab__clickable");
                }
                else
                {
                    kvp.Key.RemoveFromClassList("tab__selected");
                    kvp.Key.AddToClassList("tab__clickable");
                }
                
                kvp.Value.SetDisplay(isThisTab);
            }
        }
            
        public void SelectTab(string tab)
        {
            SelectTab(GetTabByKey(tab));
        }
    }
}