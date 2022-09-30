using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace KDebugger.DebugPanel.TabSystem
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-31999)]
    public sealed class KTabController : MonoBehaviour
    {
        [Header("Prefabs")]
        [SerializeField] private KTabButton _tabButtonPrefab;

        [Header("Components")]
        [SerializeField] private RectTransform _tabButtonsContainer;
        [SerializeField] private RectTransform _tabContainer;
        [SerializeField] private TextMeshProUGUI _tabTitleText;

        public KTab ActiveTab { get; private set; }

        public event Action<KTab> ActiveTabChanged;

        private readonly List<KTab> _tabs = new List<KTab>(5);

        private void Awake()
        {
            foreach (var tab in KSettings.Instance.EnabledTabs)
            {
                if (tab == null) continue;
                
                AddTab(tab);
            }

            if (_tabs.Count > 0)
            {
                ShowTab(_tabs.First(t => t.SortIndex == _tabs.Min(kt => kt.SortIndex)));
            }
        }

        public KTab GetTab(string id)
        {
            return _tabs.FirstOrDefault(t => string.Equals(t.Id, id, StringComparison.CurrentCultureIgnoreCase));
        }

        public void AddTab(KTab tab, bool isPrefab = true)
        {
            if (isPrefab)
            {
                tab = Instantiate(tab, _tabContainer, false);
            }
            else
            {
                tab.transform.SetParent(_tabContainer, false);
            }
            
            var button = Instantiate(_tabButtonPrefab, _tabButtonsContainer, false);
            
            button.Setup(this, tab.Title, tab.Icon, tab);
            tab.Setup(button);
            
            _tabs.Add(tab);
            
            SortTabs();
        }

        public void RemoveTab(KTab tab)
        {
            if (!_tabs.Contains(tab)) return;
            
            Destroy(tab.AttachedButton);
            Destroy(tab);
            
            _tabs.Remove(tab);
            
            SortTabs();
        }

        public void ShowTab(KTab tab)
        {
            if (!_tabs.Contains(tab))
            {
                throw new ArgumentException("Tab is not a member of this tab controller", nameof(tab));
            }
            
            foreach (var kTab in _tabs)
            {
                var tabActive = kTab == tab;
                
                kTab.gameObject.SetActive(tabActive);
                kTab.AttachedButton.SetInteractable(!tabActive);
                
                if (!kTab.gameObject.activeSelf) continue;

                _tabTitleText.SetText(kTab.Title.ToUpper());
                
                ActiveTab = kTab;
                ActiveTabChanged?.Invoke(kTab);
            }
        }

        public void ShowTabObject(GameObject tabObject)
        {
            ActiveTab = null;
            
            
        }
        
        private void SortTabs()
        {
            _tabs.Sort((tab1, tab2) => tab1.SortIndex.CompareTo(tab2.SortIndex));

            for (var i = 0; i < _tabs.Count; i++)
            {
                if (_tabs[i].AttachedButton != null)
                {
                    _tabs[i].AttachedButton.transform.SetSiblingIndex(i);
                }
            }
        }
    }
}