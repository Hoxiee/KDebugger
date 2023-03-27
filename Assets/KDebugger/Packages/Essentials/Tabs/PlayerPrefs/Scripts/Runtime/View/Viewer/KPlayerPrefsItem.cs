using KDebugger.Packages.Essentials.Tabs.PlayerPrefs.PlayerPrefsAccessor;
using KDebugger.Plugins.VirtualList;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Packages.Essentials.Tabs.PlayerPrefs.View.Viewer
{
    public sealed class KPlayerPrefsItem : KMonoBehaviour, IViewFor<PPrefsEntry>
    {
        [SerializeField] private TextMeshProUGUI _keyText;
        [SerializeField] private TextMeshProUGUI _valueText;
        [SerializeField] private TextMeshProUGUI _typeText;
        [Space]
        [SerializeField] private Button _deleteButton;
        [SerializeField] private Button _showMoreButton;

        public PPrefsEntry PPrefsEntry { get; private set; }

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

        public void Set(PPrefsEntry value)
        {
            _keyText.SetText($"<color=#808080><size=22><b>KEY:   </b></size></color>{value.Key}");
            _valueText.SetText($"<color=#808080><size=22><b>VALUE: </b></size></color>{value.Value}");

            _typeText.SetText($"{value.Type.ToString()}");

            PPrefsEntry = value;
        }

        private void Delete()
        {
            KDebug.Tabs.GetPlayerPrefs().PlayerPrefsViewer.DeleteKey(PPrefsEntry.Key);
        }

        private void ShowMore()
        {
            KDebug.Tabs.GetPlayerPrefs().OpenInfoViewer(PPrefsEntry);
        }
    }
}