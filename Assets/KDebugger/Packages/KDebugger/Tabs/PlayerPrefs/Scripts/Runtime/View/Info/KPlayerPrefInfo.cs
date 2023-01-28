using Kato.PlayerPrefs.Accessor;
using KDebugger.Packages.KDebugger.Tabs.PlayerPrefs.View.Viewer;
using KDebugger.Systems.ParameterSystem.Parameters;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.UI.Windows;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KDebugger.Packages.KDebugger.Tabs.PlayerPrefs.View.Info
{
    public sealed class KPlayerPrefInfo : KMonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private KPopupWindow _popupWindow;
        [Space]
        [SerializeField] private RectTransform _content;
        [SerializeField] private KStringParameter _typeParameter;
        [SerializeField] private KStringParameter _keyParameter;
        [Space]
        [SerializeField] private Button _cancelButton;
        [SerializeField] private Button _deleteButton;
        [SerializeField] private Button _saveButton;

        [Header("Views")]
        [SerializeField] private KPlayerPrefsViewer _playerPrefsViewer;

        private PPrefsEntry _entry;
        private KParameterBase _valueParameter;
        private KStringParameter _stringParameter;
        private KNumberParameter _numberParameter;

        private void Awake()
        {
            _typeParameter.Setup("null", "Type");
            _keyParameter.Setup("null", "Key");
            
            _stringParameter = (KStringParameter) KDebug.InternalSettings.ParameterHolder.GetParameter<string>();
            _numberParameter = (KNumberParameter) KDebug.InternalSettings.ParameterHolder.GetParameter<float>();
            
            Close();
            
            _popupWindow.WindowClose += Reset;
            
            _cancelButton.onClick.AddListener(Close);
            _deleteButton.onClick.AddListener(Delete);
            _saveButton.onClick.AddListener(Save);
        }
        
        private void Reset()
        {
            _entry = default;
            
            if (_typeParameter) _typeParameter.SetValue(string.Empty);
            if (_keyParameter) _keyParameter.SetValue(string.Empty);
            
            if (_valueParameter) Destroy(_valueParameter.gameObject);
            
            // if (_saveButton) _saveButton.gameObject.SetActive(false);
        }
        
        public void SetEntry(PPrefsEntry entry)
        {
            _entry = entry;
            
            _typeParameter.SetValue(entry.Type.ToString());
            _keyParameter.SetValue(entry.Key);

            switch (entry.Type)
            {
                case PlayerPrefsType.String:
                {
                    _valueParameter = Instantiate(_stringParameter, _content);
                    _valueParameter.Setup(entry.Value, "Value (string)");
                    
                    break;
                }
                case PlayerPrefsType.Float:
                {
                    _valueParameter = Instantiate(_numberParameter, _content);
                    _valueParameter.Setup(float.TryParse(entry.Value, out var v) ? v : 0.0f, "Value (float)");
                    
                    break;
                }
                case PlayerPrefsType.Int:
                {
                    _valueParameter = Instantiate(_numberParameter, _content);
                    _valueParameter.Setup(int.TryParse(entry.Value, out var v) ? v : 0, "Value (int)");
                    
                    break;
                }
            }

            // _valueParameter.ValueChanged += v => OnValueChanged(v.ToString());
        }
        
        internal void Open()
        {
            _popupWindow.Show();
        }
        
        internal void Close()
        {
            _popupWindow.Hide();
        }
        
        private void Delete()
        {
            UnityEngine.PlayerPrefs.DeleteKey(_entry.Key);
            
            _playerPrefsViewer.Refresh();
            
            Close();
        }
        
        private void Save()
        {
            var entry = new PPrefsEntry(_entry.Type, _entry.Key, _valueParameter.GetValue().ToString());
            
            KDebug.Tabs.GetPlayerPrefs().PlayerPrefsViewer.SetValueToEntry(entry);
            
            _saveButton.gameObject.SetActive(false);
            
            EventSystem.current.SetSelectedGameObject(_saveButton.gameObject);
            
            _playerPrefsViewer.Refresh();
        }
        
        // private void OnValueChanged(string arg)
        // {
        //     _saveButton.gameObject.SetActive(_entry.Value != arg);
        // }
    }
}