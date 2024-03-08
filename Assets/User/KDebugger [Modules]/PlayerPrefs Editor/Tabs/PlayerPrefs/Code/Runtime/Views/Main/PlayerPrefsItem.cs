using KDebugger.Core;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.ShizoGames.PlayerPrefsAccessor;
using KDebugger.Plugins.VirtualList;
using KDebugger.Services.Styling;
using KDebugger.Services.Styling.Binding;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.PlayerPrefs.Views.Main
{
    public sealed class PlayerPrefsItem : DebugBehaviour, IViewFor<PPrefsEntry>
    {
        [ThemeEntrySelector("KDebugger")]
        [SerializeField] private string _labelColorKey = "Colors / Text / Label";
        
        [Space]
        [SerializeField] private TextMeshProUGUI _keyText;
        [SerializeField] private TextMeshProUGUI _valueText;
        [SerializeField] private TextMeshProUGUI _typeText;
        
        [Space]
        [SerializeField] private Button _showMoreButton;

        public PPrefsEntry PPrefsEntry { get; private set; }
        
        private string _labelColorHex = "BCBCBC";
        
        protected override void Awaked()
        {
            OnThemeChanged(KBootSettings.ThemeDatabase.CurrentTheme);
            
            KBootSettings.ThemeDatabase.ThemeChanged += OnThemeChanged;
        }

        protected override void Destroyed()
        {
            KBootSettings.ThemeDatabase.ThemeChanged -= OnThemeChanged;
        }

        private void OnEnable()
        {
            _showMoreButton.onClick.AddListener(ShowMore);
        }

        private void OnDisable()
        {
            _showMoreButton.onClick.RemoveListener(ShowMore);
        }

        public void Set(PPrefsEntry value)
        {
            _keyText.SetText($"<color=#{_labelColorHex}><size=22><b>KEY:   </b></size></color>{value.Key}");
            _valueText.SetText($"<color=#{_labelColorHex}><size=22><b>VALUE: </b></size></color>{value.Value}");

            _typeText.SetText($"{value.Type.ToString()}");

            PPrefsEntry = value;
        }

        private void ShowMore()
        {
            KDebug.Tabs.PlayerPrefs.TabInstance.Show_InfoPopup(PPrefsEntry);
        }
        
        private void OnThemeChanged(Theme theme)
        {
            if (theme.TryGetBinder<Graphic_ColorBinder>(_labelColorKey, out var binder))
            {
                _labelColorHex = ColorUtility.ToHtmlStringRGB(binder.Color);
            }
        }
    }
}