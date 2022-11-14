using Kato.PlayerPrefs.Accessor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VirtualList;

namespace KDebugger.Tabs.PlayerPrefs.View.PrefsView.Elements
{
    [DisallowMultipleComponent]
    public sealed class KPlayerPrefsItem : MonoBehaviour, IViewFor<PlayerPrefsEntry>
    {
        [SerializeField] private TextMeshProUGUI _keyText;
        [SerializeField] private TextMeshProUGUI _valueText;
        [SerializeField] private TextMeshProUGUI _typeText;
        [Space]
        [SerializeField] private Button _deleteButton;
        [SerializeField] private Button _showMoreButton;

        public PlayerPrefsEntry PlayerPrefsEntry { get; private set; }

        private void OnEnable()
        {
            _deleteButton.onClick.AddListener(Delete);
            _showMoreButton.onClick.AddListener(ShowMore);
        }

        private void OnDisable()
        {
            _deleteButton.onClick.RemoveListener(Delete);
            _showMoreButton.onClick.RemoveListener(ShowMore);
        }

        public void Set(PlayerPrefsEntry value)
        {
            _keyText.SetText($"<color=#808080><size=22><b>KEY:   </b></size></color>{value.Key}");
            _valueText.SetText($"<color=#808080><size=22><b>VALUE: </b></size></color>{value.Value}");

            _typeText.SetText($"{value.Type.ToString()}");

            PlayerPrefsEntry = value;
        }

        private void Delete()
        {
            KDebug.Tabs.GetPlayerPrefs().PlayerPrefsView.DeleteKey(PlayerPrefsEntry.Key);
        }

        private void ShowMore()
        {
            KDebug.Tabs.GetPlayerPrefs().OpenInfoViewer(PlayerPrefsEntry);
        }
    }
}