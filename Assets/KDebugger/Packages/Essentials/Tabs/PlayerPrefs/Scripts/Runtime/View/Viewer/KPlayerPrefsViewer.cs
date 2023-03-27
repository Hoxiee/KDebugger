using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Packages.Essentials.Tabs.PlayerPrefs.PlayerPrefsAccessor;
using KDebugger.Packages.Essentials.Tabs.PlayerPrefs.View.AddPlayerPref;
using KDebugger.Plugins.VirtualList;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Packages.Essentials.Tabs.PlayerPrefs.View.Viewer
{
    public sealed class KPlayerPrefsViewer : KMonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private RectTransform _content;
        [SerializeField] private RectTransform _emptyMessage;
        [Space]
        [SerializeField] private VirtualVerticalList _virtualLayout;
        [SerializeField] private ScrollRect _scrollRect;
        
        [Header("Toolbar")]
        [SerializeField] private TMP_InputField _searchInput;
        [Space]
        [SerializeField] private Button _clearAllButton;
        [SerializeField] private Button _refreshButton;
        [SerializeField] private Button _addButton;
        
        [Header("Views")]
        [SerializeField] private KAddPlayerPref _addPlayerPrefPopup;
    
        private List<PPrefsEntry> _visibleEntries;

        private void Awake()
        {
            _content.gameObject.SetActive(true);
            _emptyMessage.gameObject.SetActive(false);
            
            _clearAllButton.onClick.AddListener(DeleteAll);
            _refreshButton.onClick.AddListener(Refresh);
            _addButton.onClick.AddListener(_addPlayerPrefPopup.Open);
            
            _searchInput.onValueChanged.AddListener(Refresh);
        }

        internal void Refresh()
        {
            _visibleEntries = PPrefsAccessor.RetrieveUsingCurrentPlatformAccessor();

            if (_visibleEntries == null)
            {
                _virtualLayout.Clear();
                
                return;
            }
            
            if (KDebug.Tabs.GetPlayerPrefs().Settings.HideUnnecessaryPrefs)
            {
                foreach (var playerPref in KDebug.Tabs.GetPlayerPrefs().Settings.HiddenPlayerPrefs)
                {
                    if (playerPref.EndsWith("*"))
                    {
                        _visibleEntries.RemoveAll(t => t.Key.StartsWith(playerPref.TrimEnd('*')));
                        
                        continue;
                    }

                    _visibleEntries.RemoveAll(t => t.Key == playerPref);
                }
            }

            if (!string.IsNullOrEmpty(_searchInput.text))
            {
                _visibleEntries = _visibleEntries.Where(t => t.Key.Contains(_searchInput.text)).ToList();
            }

            if (_visibleEntries == null)
            {
                _virtualLayout.Clear();
                
                return;
            }

            _content.gameObject.SetActive(_visibleEntries.Count != 0);
            _emptyMessage.gameObject.SetActive(_visibleEntries.Count == 0);

            _virtualLayout.SetSource(new SimpleSource<PPrefsEntry, KPlayerPrefsItem>(_visibleEntries));

            AdjustScrollRect(1);
        }

        private void Refresh(string arg) => Refresh();

        internal void AdjustScrollRect(float value = 0)
        {
            value = value <= 0 ? 0 : 1;
            
            _scrollRect.verticalNormalizedPosition = value;
            
            _virtualLayout.Invalidate();
        }

        internal void SetValueToEntry(PPrefsEntry entry)
        {
            switch (entry.Type)
            {
                case PlayerPrefsType.String:
                    UnityEngine.PlayerPrefs.SetString(entry.Key, entry.Value);
                    break;
                case PlayerPrefsType.Float:
                    if (float.TryParse(entry.Value, out var floatValue))
                    {
                        UnityEngine.PlayerPrefs.SetFloat(entry.Key, floatValue);
                    }
                    break;
                case PlayerPrefsType.Int:
                    if (int.TryParse(entry.Value, out var intValue))
                    {
                        UnityEngine.PlayerPrefs.SetInt(entry.Key, intValue);
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            Refresh();
        }

        internal void DeleteAll()
        {
            UnityEngine.PlayerPrefs.DeleteAll();
            
            Refresh();
        }

        internal void DeleteKey(string key)
        {
            UnityEngine.PlayerPrefs.DeleteKey(key);
            
            Refresh();
        }
    }
}