using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Tabs.PlayerPrefs.Accessor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VirtualList;

namespace KDebugger.Tabs.PlayerPrefs.Containers
{
    public sealed class KPlayerPrefsViewer : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private VirtualVerticalList _virtualLayout;
        [SerializeField] private ScrollRect _scrollRect;

        [Header("Toolbar")]
        [SerializeField] private TextMeshProUGUI _keyCounterText;
        [Space]
        [SerializeField] private TMP_InputField _searchInput;
        [Space]
        [SerializeField] private Button _clearAllButton;
        [SerializeField] private Button _refreshButton;
        [SerializeField] private Button _addButton;

        private List<PlayerPrefsEntry> _visibleEntries;

        private void Awake()
        {
            _clearAllButton.onClick.AddListener(ClearAll);
            _refreshButton.onClick.AddListener(Refresh);
            _addButton.onClick.AddListener(AddEntry);
            
            _searchInput.onValueChanged.AddListener(Refresh);
        }

        internal void Refresh()
        {
            var allEntries = PlayerPrefsAccessor.RetrieveUseCurrentPlatformAccessor();

            if (allEntries == null)
            {
                _virtualLayout.Clear();
                
                return;
            }

            _visibleEntries = !string.IsNullOrEmpty(_searchInput.text)
                ? allEntries.Where(t => t.Key.Contains(_searchInput.text)).ToList()
                : allEntries;

            if (_visibleEntries == null)
            {
                _virtualLayout.Clear();
                
                return;
            }

            foreach (var playerPref in KDebug.Tabs.GetPlayerPrefs().Settings.HiddenPlayerPrefs)
            {
                var index = playerPref.EndsWith("*")
                    ? _visibleEntries.FindIndex(t => t.Key.StartsWith(playerPref.TrimEnd('*')))
                    : _visibleEntries.FindIndex(t => t.Key == playerPref);
                
                if (index == -1) continue;
                
                _visibleEntries.RemoveAt(index);
            }

            // TODO: Add update waiting
            _virtualLayout.SetSource(new SimpleSource<PlayerPrefsEntry, KPlayerPrefsItem>(_visibleEntries));

            AdjustScrollRect(1);

            _keyCounterText.SetText($"Keys: {_visibleEntries.Count.ToString()}");
        }

        private void Refresh(string arg) => Refresh();
        
        internal void AdjustScrollRect(float value = 0)
        {
            value = value <= 0 ? 0 : 1;
            
            _scrollRect.verticalNormalizedPosition = value;
            
            _virtualLayout.Invalidate();
        }

        internal void AddEntry()
        {
            
        }

        internal void SetValueToEntry(PlayerPrefsEntry entry)
        {
            Debug.Log($"key: {entry.Key}  ||  value: {entry.Value}  ||  type: {entry.Type.ToString()}");
            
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
                        UnityEngine.PlayerPrefs.SetFloat(entry.Key, intValue);
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            Refresh();
        }

        internal void ClearAll()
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