using System;
using System.Collections.Generic;
using KDebugger.Packages.Essentials.Tabs.PlayerPrefs.View.Viewer;
using KDebugger.Systems.ParameterSystem.Parameters;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.UI.Components.Responsive;
using KDebugger.UI.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Packages.Essentials.Tabs.PlayerPrefs.View.AddPlayerPref
{
    public sealed class KAddPlayerPref : KMonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private KPopupWindow _popupWindow;
        [Space]
        [SerializeField] private RectTransform _content;
        [SerializeField] private KDropdownParameter _typeParameter;
        [SerializeField] private KStringParameter _keyParameter;
        [Space]
        [SerializeField] private Button _cancelButton;
        [SerializeField] private Button _saveButton;

        [Header("Views")]
        [SerializeField] private KPlayerPrefsViewer _playerPrefsViewer;

        private KParameterBase _valueInput;

        private KStringParameter _stringParameter;
        // private KStringParameter StringParameter => _stringParameter
        //     ? _stringParameter
        //     : KDebug.InternalSettings.ParameterHolder.GetParameter<KStringParameter>();
            
        private KNumberParameter _numberParameter;
        // private KNumberParameter NumberParameter => _numberParameter
        //     ? _numberParameter
        //     : KDebug.InternalSettings.ParameterHolder.GetParameter<KNumberParameter>();

        private void Awake()
        {
            _typeParameter.SetOptions(new List<string>
            {
                "String",
                "Float",
                "Int",
            });
            
            _stringParameter = (KStringParameter) KDebug.InternalSettings.ParameterHolder.GetParameter<string>();
            _numberParameter = (KNumberParameter) KDebug.InternalSettings.ParameterHolder.GetParameter<float>();

            _typeParameter.Setup("String");
            _keyParameter.Setup(string.Empty);

            ChangeParameterType(_typeParameter.GetValue());
            
            Close();
            
            _popupWindow.WindowOpen += ChangeSaveButtonStatus;
            _popupWindow.WindowClose += Reset;
            
            _typeParameter.ValueChanged += ChangeParameterType;
            _keyParameter.ValueChanged += _ => ChangeSaveButtonStatus();

            _cancelButton.onClick.AddListener(Close);
            _saveButton.onClick.AddListener(Save);
        }
        
        private void Reset()
        {
            if (_keyParameter) _keyParameter.SetValue(string.Empty);
        }

        internal void Open()
        {
            _popupWindow.Show();
        }
        
        internal void Close()
        {
            _popupWindow.Hide();
        }
        
        private void ChangeSaveButtonStatus()
        {
            var value = _keyParameter.GetValue().ToString();

            _saveButton.interactable = !string.IsNullOrEmpty(value) && !UnityEngine.PlayerPrefs.HasKey(value);
        }
        
        private void ChangeParameterType(object type)
        {
            if (_valueInput)
            {
                Destroy(_valueInput.gameObject);
            }

            switch (type.ToString().ToLower())
            {
                case "string":
                {
                    _valueInput = Instantiate(_stringParameter, _content);
                    _valueInput.Setup(string.Empty, "Value (string)");
                    
                    break;
                }
                case "float":
                {
                    _valueInput = Instantiate(_numberParameter, _content);
                    _valueInput.Setup(0.0f, "Value (float)");
                    
                    break;
                }
                case "int":
                {
                    _valueInput = Instantiate(_numberParameter, _content);
                    _valueInput.Setup(0, "Value (int)");
                    
                    break;
                }
            }

            var responsiveRectTransform = _valueInput.GetComponent<KResponsiveRectTransform>();
            
            responsiveRectTransform.SetRefreshMode(KResponsive.RefreshMode.Default);
            responsiveRectTransform.SetInitialProfile();
        }

        private void Save()
        {
            switch (_typeParameter.GetValue().ToString().ToLower())
            {
                case "string":
                    UnityEngine.PlayerPrefs.SetString(_keyParameter.GetValue().ToString(), Convert.ToString(_valueInput.GetValue()));
                    break;
                case "float":
                    UnityEngine.PlayerPrefs.SetFloat(_keyParameter.GetValue().ToString(), Convert.ToSingle(_valueInput.GetValue()));
                    break;
                case "int":
                    UnityEngine.PlayerPrefs.SetInt(_keyParameter.GetValue().ToString(), Convert.ToInt32(_valueInput.GetValue()));
                    break;
            }
            
            UnityEngine.PlayerPrefs.Save();
            
            _playerPrefsViewer.Refresh();
            
            Close();
        }
    }
}