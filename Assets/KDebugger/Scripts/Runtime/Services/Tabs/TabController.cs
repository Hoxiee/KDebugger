using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.Tabs
{
    [DisallowMultipleComponent]
    public sealed class TabController : DebugBehaviour
    {
        [SerializeField] private RectTransform _tabButtonsContainer;
        [SerializeField] private RectTransform _tabContainer;
        [SerializeField] private TextMeshProUGUI _tabTitleText;
        
        [Header("Prefabs")]
        [SerializeField] private TabButton _tabButtonPrefab;
        
        public event Action<DebugTab> ActiveTabChanged;
        
        private readonly List<DebugTab> _tabs = new List<DebugTab>();
        
        public DebugTab ActiveTab { get; private set; }
        
        public bool HasTab<T>() where T : DebugTab
        {
            return (bool) GetTab<T>();
        }
        
        public bool TryGetTab<T>(out T tab) where T : DebugTab
        {
            tab = GetTab<T>();

            return (bool) tab;
        }
        
        public T GetTab<T>() where T : DebugTab
        {
            return (T) _tabs.FirstOrDefault(t => t is T);
        }

        public void AddTab(DebugTab tab, RectTransform container = null, bool instantiate = true)
        {
            if (instantiate)
            {
                tab = Instantiate(tab, container ? container : _tabContainer, false);
            }
            else
            {
                tab.transform.SetParent(container ? container : _tabContainer, false);
            }
            
            tab.Setup(this);
            
            if (tab.CreateButton)
            {
                var tabButton = Instantiate(_tabButtonPrefab, _tabButtonsContainer, false);
                
                tabButton.Setup(this, tab);
            }

            _tabs.Add(tab);
            
            SortTabs();
        }
        
        public void RemoveTab(DebugTab tab)
        {
            if (!_tabs.Contains(tab)) return;
            
            if (tab.CreateButton && tab.AttachedButton)
            {
                Destroy(tab.AttachedButton.gameObject);
            }
            
            tab.Dispose();
            
            Destroy(tab);
            
            _tabs.Remove(tab);
            
            SortTabs();
        }

        public void ShowTab<T>() where T : DebugTab
        {
            var tab = _tabs.FirstOrDefault(t => t is T);

            if (tab)
            {
                ShowTab(tab);
            }
        }
        
        public void ShowTab(DebugTab tab)
        {
            if (!_tabs.Contains(tab))
            {
                throw new ArgumentException("Tab is not a member of this Tab Controller", nameof(tab));
            }
            
            foreach (var tabObj in _tabs)
            {
                tabObj.gameObject.SetActive(tabObj == tab);

                if (tabObj.gameObject.activeSelf)
                {
                    tabObj.OnTabEnter();
                    
                    _tabTitleText.SetText(tabObj.Title.ToUpper());
                    
                    ActiveTab = tabObj;
                    ActiveTabChanged?.Invoke(tabObj);
                }
                else
                {
                    tabObj.OnTabExit();
                }
            }
        }
        
        private void SortTabs()
        {
            _tabs.Sort((tab1, tab2) => tab1.SortIndex.CompareTo(tab2.SortIndex));

            for (var i = 0; i < _tabs.Count; i++)
            {
                var tab = _tabs[i];
                
                if (tab && tab.CreateButton)
                {
                    tab.AttachedButton.transform.SetSiblingIndex(i);
                }
            }
        }
    }
}