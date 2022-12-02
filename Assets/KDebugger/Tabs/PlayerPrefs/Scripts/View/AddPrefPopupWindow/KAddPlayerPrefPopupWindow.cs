using System;
using System.Collections.Generic;
using KDebugger.Systems.ParameterSystem.Parameters;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.Tabs.PlayerPrefs.View.PrefsView;
using KDebugger.UI.Windows.Popup;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.PlayerPrefs.View.AddPrefPopupWindow
{
    public sealed class KAddPlayerPrefPopupWindow : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private KPlayerPrefsView _playerPrefsView;
        [SerializeField] private KPopupWindow _popupWindow;

        [Header("Components")]
        [SerializeField] private RectTransform _content;
        [Space]
        [SerializeField] private KDropdownParameter _typeParameter;
        [SerializeField] private KStringParameter _keyParameter;
        [Space]
        [SerializeField] private Button _saveButton;

        [Header("Parameter Prefabs")]
        [SerializeField] private KStringParameter _stringParameter;
        [SerializeField] private KNumberParameter _numberParameter;

        private KParameterBase _valueInput;

        private void Awake()
        {
            _typeParameter.SetOptions(new List<string>
            {
                "String",
                "Float",
                "Int",
            });

            _typeParameter.Setup("String");
            _keyParameter.Setup(string.Empty);

            ChangeParameterType(_typeParameter.GetValue());

            Close();

            _popupWindow.WindowOpen += ChangeSaveButtonStatus;
            _popupWindow.WindowClose += Reset;
            _typeParameter.ValueChanged += ChangeParameterType;
            _keyParameter.ValueChanged += _ => ChangeSaveButtonStatus();

            _saveButton.onClick.AddListener(Save);
        }

        private void Reset()
        {
            _keyParameter.SetValue(string.Empty);
        }
        
        internal void Open()
        {
            _popupWindow.Open();
        }

        internal void Close()
        {
            _popupWindow.Close();
        }

        private void ChangeSaveButtonStatus()
        {
            var stringValue = _keyParameter.GetValue().ToString();

            _saveButton.interactable = !string.IsNullOrEmpty(stringValue) && !UnityEngine.PlayerPrefs.HasKey(stringValue);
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
                    var stringParameter = Instantiate(_stringParameter, _content);
                    stringParameter.Setup(string.Empty, typeof(string));

                    _valueInput = stringParameter;
                    _valueInput.LabelText = "Value (string)";
                    break;
                case "float":
                    var floatParameter = Instantiate(_numberParameter, _content);
                    floatParameter.Setup(0.0f, typeof(float));

                    _valueInput = floatParameter;
                    _valueInput.LabelText = "Value (float)";
                    break;
                case "int":
                    var intParameter = Instantiate(_numberParameter, _content);
                    intParameter.Setup(0, typeof(int));

                    _valueInput = intParameter;
                    _valueInput.LabelText = "Value (int)";
                    break;
            }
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
            
            _playerPrefsView.Refresh();
            
            Close();
        }
    }
}