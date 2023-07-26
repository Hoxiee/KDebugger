using System;
using KDebugger.Core.Components;
using KDebugger.Plugins.ShizoGames.PlayerPrefsAccessor;
using KDebugger.Services.VisualParameters.Parameters;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KDebugger.Tabs.PlayerPrefs.Popups
{
    public sealed class PlayerPrefsInfoPopup : DebugBehaviourUI
    {
        [SerializeField] private DebugPopupWindow _popupWindow;
        
        [Space]
        [SerializeField] private TextMeshProUGUI _key;
        [SerializeField] private TextMeshProUGUI _type;
        
        [Space]
        [SerializeField] private Button _cancelButton;
        [SerializeField] private Button _deleteButton;
        [SerializeField] private Button _saveButton;
        
        [Header("Value Visual Parameters")]
        [SerializeField] private NumberVisualParameter _intParameter;
        [SerializeField] private NumberVisualParameter _floatParameter;
        [SerializeField] private StringVisualParameter _stringParameter;
        
        private PPrefsEntry _entry;

        protected override void Awaked()
        {
            _key.SetText("null");
            _type.SetText("null");
            
            _intParameter.Setup(typeof(int), "Value");
            _floatParameter.Setup(typeof(float), "Value");
            _stringParameter.Setup("Value");

            ResetAndDisableValueInput();
            
            Hide();

            _popupWindow.WindowHidden += ResetAll;
            
            _cancelButton.onClick.AddListener(Hide);
            _deleteButton.onClick.AddListener(Delete);
            _saveButton.onClick.AddListener(Save);
        }

        public void ShowEntry(PPrefsEntry entry)
        {
            _entry = entry;
            
            _key.SetText(entry.Key);
            _type.SetText(entry.Type.ToString());
            
            ResetAndDisableValueInput();

            switch (entry.Type)
            {
                case PlayerPrefsType.String:
                    _stringParameter.gameObject.SetActive(true);
                    _stringParameter.SetValueSilent(entry.Value);
                    break;
                case PlayerPrefsType.Float:
                    _floatParameter.gameObject.SetActive(true);
                    _floatParameter.SetValueSilent(float.Parse(entry.Value));
                    break;
                case PlayerPrefsType.Int:
                    _intParameter.gameObject.SetActive(true);
                    _intParameter.SetValueSilent(int.Parse(entry.Value));
                    break;
            }
            
            _popupWindow.Show();
        }
        
        public void Hide()
        {
            _popupWindow.Hide();
        }

        private void Delete()
        {
            KDebug.Tools.PlayerPrefs.TabInstance.DeleteKey(_entry.Key);
            
            Hide();
        }

        private void Save()
        {
            PPrefsEntry entry;
            
            switch (_entry.Type)
            {
                case PlayerPrefsType.String:
                    entry = new PPrefsEntry(_entry.Type, _entry.Key, _stringParameter.Value);
                    break;
                case PlayerPrefsType.Float:
                    entry = new PPrefsEntry(_entry.Type, _entry.Key, Convert.ToSingle(_floatParameter.Value).ToString());
                    break;
                case PlayerPrefsType.Int:
                    entry = new PPrefsEntry(_entry.Type, _entry.Key, Convert.ToInt32(_intParameter.Value).ToString());
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            KDebug.Tools.PlayerPrefs.TabInstance.SetValueToEntry(entry);
            
            EventSystem.current.SetSelectedGameObject(_saveButton.gameObject);
            
            Hide();
        }

        private void ResetAll()
        {
            _entry = default;
            
            _type.SetText(string.Empty);
            _key.SetText(string.Empty);
            
            ResetAndDisableValueInput();
        }

        private void ResetValueInput()
        {
            _intParameter.SetDefaultValueSilent();
            _floatParameter.SetDefaultValueSilent();
            _stringParameter.SetDefaultValueSilent();
        }

        private void ResetAndDisableValueInput()
        {
            _intParameter.gameObject.SetActive(false);
            _floatParameter.gameObject.SetActive(false);
            _stringParameter.gameObject.SetActive(false);
            
            ResetValueInput();
        }
    }
}