using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.DebugPanel.TabSystem.Tab;
using TMPro;
using UnityEngine;

namespace KDebugger.DebugPanel.TabSystem
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-31999)]
    public sealed class KTabController : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private RectTransform _tabButtonsContainer;
        [SerializeField] private RectTransform _tabContainer;
        [SerializeField] private TextMeshProUGUI _tabTitleText;

        public RectTransform TabContainer => _tabContainer;
        public RectTransform TabButtonsContainer => _tabButtonsContainer;

        public List<KTabBase> Tabs { get; } = new List<KTabBase>(10);
        public KTabBase ActiveTab { get; private set; }

        public event Action<KTabBase> ActiveTabChanged;

        private void Awake()
        {
            foreach (var tab in KSettings.Instance.EnabledTabs)
            {
                if (tab == null) continue;
                
                AddTab(tab);
            }

            var tabs = GetTabs<KTab>();
            if (tabs.Any())
            {
                ShowTab(tabs.First(t => t.SortIndex == tabs.Min(kt => kt.SortIndex)));
            }
        }

        public T GetTab<T>(string id) where T : KTabBase
        {
            return (T) GetTab(id);
        }

        public KTabBase GetTab(string id)
        {
            return Tabs.FirstOrDefault(t => string.Equals(t.Id, id, StringComparison.CurrentCultureIgnoreCase));
        }

        public bool HasTab(string id)
        {
            return GetTab(id);
        }

        public void AddTab(KTabBase tab, bool isPrefab = true)
        {
            if (isPrefab)
            {
                tab = Instantiate(tab, _tabContainer, false);
            }
            else
            {
                tab.transform.SetParent(_tabContainer, false);
            }
            
            tab.Setup(this);

            Tabs.Add(tab);

            SortTabs();
        }

        public void RemoveTab(KTabBase tab)
        {
            if (!Tabs.Contains(tab)) return;
            
            tab.Uninstall();
            
            Destroy(tab);
            
            Tabs.Remove(tab);
            
            SortTabs();
        }

        public void ShowTab(KTabBase tab)
        {
            if (!Tabs.Contains(tab))
            {
                throw new ArgumentException("Tab is not a member of this Tab Controller", nameof(tab));
            }
            
            foreach (var kTab in Tabs)
            {
                kTab.gameObject.SetActive(kTab == tab);

                if (kTab.gameObject.activeSelf)
                {
                    kTab.OnTabEnter();
                    
                    _tabTitleText.SetText(kTab.Title.ToUpper());
                    
                    ActiveTab = kTab;
                    ActiveTabChanged?.Invoke(kTab);
                }
                else
                {
                    kTab.OnTabExit();
                }
            }
        }

        private void SortTabs()
        {
            Tabs.Sort((tab1, tab2) => tab1.SortIndex.CompareTo(tab2.SortIndex));

            for (var i = 0; i < Tabs.Count; i++)
            {
                var basicTab = Tabs[i] as KTab;

                if (basicTab)
                {
                    basicTab.AttachedButton.transform.SetSiblingIndex(i);

                    continue;
                }

                var extraTab = Tabs[i] as KTabExtra;

                if (extraTab)
                {
                    
                }
            }
        }

        private List<T> GetTabs<T>() where T : KTabBase
        {
            return Tabs.Where(t => t is T).Cast<T>().ToList();
        }
    }
}