using System;
using System.Runtime.CompilerServices;
using KDebugger.Core;
using KDebugger.Core.Components;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.ShizoGames.PlayerPrefsAccessor;
using KDebugger.Services.Panel;
using KDebugger.Services.VisualParameters.Parameters;
using KDebugger.Services.VisualParameters.Parameters.Impl.WithDataBinding;
using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.PlayerPrefs.Popups
{
    public sealed class AddPlayerPrefsPopup : DebugBehaviour
    {
        [SerializeField] private DebugPopupWindow _popupWindow;
        
        [Space]
        [SerializeField] private StringVisualParameter _keyParameter;
        [SerializeField] private EnumVisualParameter _typeParameter;
        
        [Space]
        [SerializeField] private Button _cancelButton;
        [SerializeField] private Button _saveButton;
        
        [Header("Value Visual Parameters")]
        [SerializeField] private NumberVisualParameter _intParameter;
        [SerializeField] private NumberVisualParameter _floatParameter;
        [SerializeField] private StringVisualParameter _stringParameter;
        
        [Resolve] private IDebugPanel _debugPanel;
        
        protected override void Awaked()
        {
            _typeParameter.Setup(PlayerPrefsType.String, typeof(PlayerPrefsType), "Type");
            _keyParameter.Setup(string.Empty, label: "Key");
            
            _intParameter.Setup(typeof(int), "Value (Int)");
            _floatParameter.Setup(typeof(float), "Value (Float)");
            _stringParameter.Setup(string.Empty, label: "Value (String)");
            
            ResetAll();
            
            SetParameterType(_typeParameter.Value);

            _popupWindow.WindowShown += SetSaveButtonStatus;
            _popupWindow.WindowHidden += ResetAll;

            _typeParameter.ValueChanged += SetParameterType;
            
            _cancelButton.onClick.AddListener(Hide);
            _saveButton.onClick.AddListener(Save);

            _keyParameter.ValueChanged += _ => SetSaveButtonStatus();
        }
        
        public void Show()
        {
            _popupWindow.Show();
        }
        
        [MethodImpl(256)]
        public void Hide()
        {
            _popupWindow.Hide();
        }
        
        private void SetParameterType(Enum value)
        {
            ResetAndDisableValueFields();
            
            switch ((PlayerPrefsType) value)
            {
                case PlayerPrefsType.String:
                    _stringParameter.gameObject.SetActive(true);
                    break;
                case PlayerPrefsType.Float:
                    _floatParameter.gameObject.SetActive(true);
                    break;
                case PlayerPrefsType.Int:
                    _intParameter.gameObject.SetActive(true);
                    break;
            }
        }

        private void SetSaveButtonStatus()
        {
            _saveButton.interactable = !string.IsNullOrWhiteSpace(_keyParameter.Value) &&
                                       !UnityEngine.PlayerPrefs.HasKey(_keyParameter.Value);
        }

        private void Save()
        {
            switch ((PlayerPrefsType) _typeParameter.Value)
            {
                case PlayerPrefsType.String:
                    UnityEngine.PlayerPrefs.SetString(_keyParameter.Value, _stringParameter.Value);
                    break;
                case PlayerPrefsType.Float:
                    UnityEngine.PlayerPrefs.SetFloat(_keyParameter.Value, Convert.ToSingle(_floatParameter.Value));
                    break;
                case PlayerPrefsType.Int:
                    UnityEngine.PlayerPrefs.SetInt(_keyParameter.Value, Convert.ToInt32(_intParameter.Value));
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            UnityEngine.PlayerPrefs.Save();
            
            KDebug.Tabs.PlayerPrefs.TabInstance.MainView_Refresh();
            
            Hide();
        }
        
        [MethodImpl(256)]
        private void ResetAll()
        {
            _keyParameter.SetDefaultValueSilent();
            
            ResetValueFields();
        }

        [MethodImpl(256)]
        private void ResetValueFields()
        {
            _intParameter.SetDefaultValueSilent();
            _floatParameter.SetDefaultValueSilent();
            _stringParameter.SetDefaultValueSilent();
        }

        [MethodImpl(256)]
        private void ResetAndDisableValueFields()
        {
            _intParameter.gameObject.SetActive(false);
            _floatParameter.gameObject.SetActive(false);
            _stringParameter.gameObject.SetActive(false);
            
            ResetValueFields();
        }
    }
}