using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using KDebugger.Plugins.ShizoGames.PlayerPrefsAccessor;
using KDebugger.Plugins.VirtualList;
using KDebugger.Services.Panel.Tabs;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.PlayerPrefs.Views.Main
{
    internal sealed class PlayerPrefsTabMainView : DebugTabView<PlayerPrefsTab>
    {
        [SerializeField] private RectTransform _content;
        [SerializeField] private RectTransform _emptyMessage;
        
        [Space]
        [SerializeField] private VirtualVerticalList _virtualLayout;
        [SerializeField] private ScrollRect _scrollRect;
        
        [Header("Toolbar")]
        [SerializeField] private TMP_InputField _searchInput;
        
        [Space]
        [SerializeField] private Button _deleteAllButton;
        [SerializeField] private Button _refreshButton;
        [SerializeField] private Button _addButton;
        
        protected override void OnSetup()
        {
            _content.gameObject.SetActive(true);
            _emptyMessage.gameObject.SetActive(false);

            if (Tab.API.TabSettings.ReadOnly)
            {
                _deleteAllButton.gameObject.SetActive(false);
                _addButton.gameObject.SetActive(false);
            }
            else
            {
                _deleteAllButton.onClick.AddListener(DeleteAll);
                _addButton.onClick.AddListener(Tab.Show_AddPlayerPrefsPopup);
            }

            _refreshButton.onClick.AddListener(Refresh);
            _searchInput.onValueChanged.AddListener(Refresh);
        }
        
        protected override void Dispose()
        {
            if (!Tab.API.TabSettings.ReadOnly)
            {
                _deleteAllButton.onClick.RemoveListener(DeleteAll);
                _addButton.onClick.RemoveListener(Tab.Show_AddPlayerPrefsPopup);
            }

            _refreshButton.onClick.RemoveListener(Refresh);
            _searchInput.onValueChanged.RemoveListener(Refresh);
        }

        public override void Refresh()
        {
            var visibleEntries = PPrefsAccessor.RetrieveUsingCurrentPlatformAccessor();

            if (visibleEntries == null)
            {
                _virtualLayout.Clear();

                return;
            }

            if (Tab.API.TabSettings.HideUnnecessaryPrefs)
            {
                foreach (var pref in Tab.API.TabSettings.HiddenPlayerPrefs)
                {
                    var regex = new Regex(pref, RegexOptions.Singleline);

                    visibleEntries.RemoveAll(t => regex.IsMatch(t.Key));
                }
            }

            if (!string.IsNullOrWhiteSpace(_searchInput.text))
            {
                visibleEntries = visibleEntries.Where(t => t.Key.Contains(_searchInput.text)).ToList();
            }

            var hasEntry = visibleEntries.Any();

            if (hasEntry)
            {
                _virtualLayout.SetSource(new SimpleSource<PPrefsEntry, PlayerPrefsItem>(visibleEntries));
            }
            else
            {
                _virtualLayout.Clear();
            }
            
            _content.gameObject.SetActive(hasEntry);
            _emptyMessage.gameObject.SetActive(!hasEntry);
            
            AdjustScrollRect(1);
        }
        
        internal void AdjustScrollRect(float value = 0)
        {
            value = Mathf.Clamp01(value);
            
            _scrollRect.verticalNormalizedPosition = value;
            
            _virtualLayout.Invalidate();
        }
        
        [MethodImpl(256)]
        private void Refresh(string searchInput)
        {
            Refresh();
        }
        
        internal void DeleteAll()
        {
            UnityEngine.PlayerPrefs.DeleteAll();
            
            Refresh();
        }
    }
}