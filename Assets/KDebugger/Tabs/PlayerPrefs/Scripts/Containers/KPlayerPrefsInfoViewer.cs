using KDebugger.Tabs.PlayerPrefs.Accessor;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using NotImplementedException = System.NotImplementedException;

namespace KDebugger.Tabs.PlayerPrefs.Containers
{
    public sealed class KPlayerPrefsInfoViewer : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private TextMeshProUGUI _typeText;
        [SerializeField] private TextMeshProUGUI _keyText;
        [SerializeField] private TMP_InputField _valueInput;
        [Space]
        [SerializeField] private Image _underline;

        [Header("Buttons")]
        [SerializeField] private Button _save;
        [SerializeField] private Button _close;

        private PlayerPrefsEntry _entry;

        private void Start()
        {
            _valueInput.onSelect.AddListener(OnSelect);
            _valueInput.onValueChanged.AddListener(OnValueChanged);
            _valueInput.onEndEdit.AddListener(OnEndEdit);
            _valueInput.onDeselect.AddListener(OnDeselect);
            
            _save.onClick.AddListener(Save);
            _close.onClick.AddListener(Close);
        }

        public void Setup(PlayerPrefsEntry entry)
        {
            _entry = entry;

            _typeText.SetText(entry.Type.ToString());
            _keyText.SetText(entry.Key);
            _valueInput.text = entry.Value;

            switch (entry.Type)
            {
                case PlayerPrefsType.String:
                    _valueInput.contentType = TMP_InputField.ContentType.Standard;
                    break;
                case PlayerPrefsType.Float:
                    _valueInput.contentType = TMP_InputField.ContentType.DecimalNumber;
                    break;
                case PlayerPrefsType.Int:
                    _valueInput.contentType = TMP_InputField.ContentType.IntegerNumber;
                    break;
            }
        }

        public void Reset()
        {
            _typeText.SetText(string.Empty);
            _keyText.SetText(string.Empty);
            _valueInput.text = string.Empty;
            _underline.gameObject.SetActive(false);
            _save.gameObject.SetActive(false);
        }

        private void Save()
        {
            var newEntry = new PlayerPrefsEntry(_entry.Type, _entry.Key, _valueInput.text);
            
            KDebug.Tabs.GetPlayerPrefs().PlayerPrefsViewer.SetValueToEntry(newEntry);
            
            _save.gameObject.SetActive(false);

            EventSystem.current.SetSelectedGameObject(_save.gameObject);
        }

        private void Close()
        {
            KDebug.Tabs.GetPlayerPrefs().OpenViewer();
            
            Reset();
        }

        private void OnSelect(string arg)
        {
            _underline.gameObject.SetActive(true);
        }

        private void OnValueChanged(string arg)
        {
            _save.gameObject.SetActive(_entry.Value != arg);
        }

        private void OnEndEdit(string arg)
        {
            _underline.gameObject.SetActive(false);
            
            _save.gameObject.SetActive(_entry.Value != arg);
        }

        private void OnDeselect(string arg)
        {
            _underline.gameObject.SetActive(false);
        }
    }
}