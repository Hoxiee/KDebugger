using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using KDebugger.Editor.Helpers.Extensions;
using UnityEngine.UIElements;

namespace KDebugger.UI.Editor.Elements
{
    public class TabView
    {
        public const string TAB_CLICKABLE_CLASS = "tab__clickable";
        
        public Dictionary<string, TabPair> Tabs { get; private set; } = new Dictionary<string, TabPair>();
        
        public VisualElement TabButtonsContainer { get; private set; }
        public VisualElement TabContentContainer { get; private set; }
        
        public TabView(VisualElement buttonsContainer, VisualElement contentContainer)
        {
            TabButtonsContainer = buttonsContainer;
            TabContentContainer = contentContainer;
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
            
            SelectTab(Tabs.Keys.FirstOrDefault());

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
            }
        }
        
        public class TabPair
        {
            public readonly VisualElement Button;
            public VisualElement Content;
            
            public TabPair(string name)
            {
                Button = new VisualElement { name = name };
                Content = new VisualElement { name = name };
            }
            
            public TabPair(string name, VisualElement tab, VisualElement content)
            {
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