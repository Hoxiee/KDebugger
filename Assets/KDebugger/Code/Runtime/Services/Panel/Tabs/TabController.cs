using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Core.ServiceLocator;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.Panel.Tabs
{
    [DisallowMultipleComponent]
    public class TabController : DebugBehaviour
    {
        [SerializeField] private RectTransform _tabButtonsContainer;
        [SerializeField] private RectTransform _tabContainer;
        [SerializeField] private TextMeshProUGUI _tabTitleText;
        
        [Header("Prefabs")]
        [SerializeField] private TabButton _tabButtonPrefab;
        
        public event Action<DebugTab> ActiveTabChanged;
        
        private readonly List<DebugTab> _tabs = new List<DebugTab>();
        
        public DebugTab ActiveTab { get; private set; }
        public byte ActiveTabIndex => (byte) _tabs.IndexOf(ActiveTab);
        
        public RectTransform TabButtonsContainer => _tabButtonsContainer;
        public RectTransform TabContainer => _tabContainer;
        public TabButton TabButtonPrefab => _tabButtonPrefab;
        
        public void Setup(DebugTabDefinition[] tabs)
        {
            if (tabs == null || !tabs.Any()) return;
            
            foreach (var tab in tabs)
            {
                if (tab == null) continue;

                Add(tab);
            }
        }
        
        public bool Has<T>() where T : DebugTab
        {
            return _tabs.Any(t => t is T);
        }
        
        public bool Has(Type tab)
        {
            return _tabs.Any(t => t.GetType() == tab);
        }
        
        public bool Has(DebugTab tab)
        {
            return _tabs.Any(t => t == tab);
        }
        
        public bool TryGet<T>(out T tab) where T : DebugTab
        {
            tab = Get<T>();

            return (bool) tab;
        }

        public bool TryGet(Type tabType, out DebugTab tab)
        {
            tab = Get(tabType);

            return (bool) tab;
        }

        public T Get<T>() where T : DebugTab
        {
            return (T) _tabs.FirstOrDefault(t => t is T);
        }
        
        public DebugTab Get(Type tab)
        {
            return _tabs.FirstOrDefault(t => t.GetType() == tab);
        }

        public void Add(DebugTab[] tabs, RectTransform container = null, bool instantiate = true, bool forceEnsureServices = false)
        {
            foreach (var tab in tabs)
            {
                Add(tab, tabButton: null, container, instantiate, forceEnsureServices);
            }
        }
        
        public void Add(DebugTab tab, TabButton tabButton = null, RectTransform container = null, 
            bool instantiate = true, bool forceEnsureServices = false)
        {
            if (!tab) return;
            if (_tabs.Contains(tab)) return;
            
            if (instantiate)
            {
                tab = Instantiate(tab, container ? container : _tabContainer, false);
            }
            else
            {
                tab.transform.SetParent(container ? container : _tabContainer, false);
            }
            
            if (forceEnsureServices)
            {
                tab.EnsureServicesWithAttributes();
            }
            
            tab.Setup(this, tabButton);

            _tabs.Add(tab);
        }
        
        public void Add(DebugTabDefinition[] tabDefinitions, RectTransform container = null, bool instantiate = true, 
            bool forceEnsureServices = false, bool forceSetupOnFirstPass = false)
        {
            foreach (var tabDefinition in tabDefinitions)
            {
                Add(tabDefinition, tabButton: null, container, instantiate, forceEnsureServices);
            }
        }
        
        public void Add(DebugTabDefinition tabDefinition, TabButton tabButton = null, RectTransform container = null, 
            bool instantiate = true, bool forceEnsureServices = false)
        {
            var tab = tabDefinition.Tab;

            if (!tab) return;
            if (_tabs.Contains(tab)) return;
            
            if (instantiate)
            {
                tab = Instantiate(tab, container ? container : _tabContainer, false);
            }
            else
            {
                tab.transform.SetParent(container ? container : _tabContainer, false);
            }
            
            if (forceEnsureServices)
            {
                tab.EnsureServicesWithAttributes();
            }
            
            tab.Setup(this, tabButton, tabDefinition.TabSettings);
            
            _tabs.Add(tab);
        }

        public void Remove(Type type)
        {
            var tab = Get(type);

            if (!tab) return;
            
            Remove(tab);
        }
        
        public void Remove(DebugTab tab)
        {
            if (!_tabs.Contains(tab)) return;

            _tabs.Remove(tab);
            
            tab.Dispose();
            
            Destroy(tab.gameObject);
            
            if (tab.AttachedButton)
            {
                Destroy(tab.AttachedButton.gameObject);
            }
        }
        
        public void ReloadActiveTab()
        {
            ActiveTab.OnTabReload();
        }
        
        public void Show<T>() where T : DebugTab
        {
            var result = _tabs.FirstOrDefault(t => t is T);

            if (result)
            {
                Show(result);
            }
        }
        
        public void Show(Type tab)
        {
            var result = _tabs.FirstOrDefault(t => t.GetType() == tab);

            if (result)
            {
                Show(result);
            }
        }
        
        public void Show(DebugTab tab)
        {
            if (!_tabs.Contains(tab))
            {
                throw new ArgumentException("Tab is not a member of this Tab Controller", nameof(tab));
            }

            var cachedActiveTab = ActiveTab;
            
            foreach (var tabObj in _tabs)
            {
                tabObj.gameObject.SetActive(tabObj == tab);

                if (tabObj.gameObject.activeSelf)
                {
                    tabObj.AttachedButton.SetInteractable(false);

                    if (tabObj.IsSetup)
                    {
                        tabObj.OnTabEnter();
                    }
                    else
                    {
                        tabObj.OnTabEnterDelayed();
                    }
                    
                    _tabTitleText.SetText(tabObj.Title.ToUpper());

                    ActiveTab = tabObj;
                    ActiveTabChanged?.Invoke(tabObj);
                }
                else
                {
                    tabObj.AttachedButton.SetInteractable(true);

                    if (tabObj == cachedActiveTab)
                    {
                        tabObj.OnTabExit();
                    }
                }
            }
        }
        
        public bool ShowByIndex(byte index)
        {
            if (index >= _tabs.Count) return false;
            
            Show(_tabs[index]);

            return true;
        }
    }
}