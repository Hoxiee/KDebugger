using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using KDebugger.Core;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.ShizoGames.ShizoUtility;
using KDebugger.Services.Settings;
using KDebugger.Services.Styling;
using KDebugger.Services.Styling.Binding;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;
using UnityEngine.Profiling;

namespace KDebugger.Services.Panel.Internal
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TextMeshProUGUI))]
    public sealed class InfoPanel : DebugBehaviour
    {
        [ThemeEntrySelector("KDebugger")]
        [SerializeField] private string _labelColorKey = "Colors / Text / Label";
        
        [Resolve] private KSettings _settings;
        
        private readonly List<Func<string>> _stringGetters = new List<Func<string>>();
        private TextMeshProUGUI _infoBarText;
        private string _labelColorHex = "BCBCBC";
        
        protected override void Awaked()
        {
            _infoBarText = GetComponent<TextMeshProUGUI>();

            _infoBarText.SetText(string.Empty);

            if (!_settings.UI.InfoPanel.Enabled)
            {
                _infoBarText.gameObject.SetActive(false);
                
                return;
            }
            
            AddDefaultElements();
            
            OnThemeChanged(KBootSettings.ThemeDatabase.CurrentTheme);
            
            KBootSettings.ThemeDatabase.ThemeChanged += OnThemeChanged;
        }
        
        protected override void Destroyed()
        {
            if (!_settings.UI.InfoPanel.Enabled) return;
            
            KBootSettings.ThemeDatabase.ThemeChanged -= OnThemeChanged;
        }
        
        protected override void Enabled()
        {
            if (!_settings.UI.InfoPanel.Enabled) return;
            
            InvokeRepeating(nameof(Refresh), 0, _settings.UI.InfoPanel.RefreshRate);
        }
        
        protected override void Disabled()
        {
            if (!_settings.UI.InfoPanel.Enabled) return;
            
            CancelInvoke(nameof(Refresh));
        }
        
        public void AddElement(string label, Func<string> func)
        {
            if (!_settings.UI.InfoPanel.Enabled) return;
            
            _stringGetters.Add(() => $"<color=#{_labelColorHex}>{label.ToUpper()}:</color> {func.Invoke()}");
        }
        
        public void AddElement(Func<string> func)
        {
            if (!_settings.UI.InfoPanel.Enabled) return;
            
            _stringGetters.Add(func);
        }

        private void Refresh()
        {
            var infoString = new StringBuilder();
            
            if (ScreenUtility.IsLandscape)
            {
                for (var i = 0; i < _stringGetters.Count; i++)
                {
                    var str = _stringGetters[i].Invoke();

                    if (string.IsNullOrEmpty(str)) continue;

                    infoString.Append($"{str}  |  ");
                }
            }
            
            if ((_settings.UI.InfoPanel.Elements & KSettings.UISettings.InfoPanelSettings.InfoBarElements.Date) != 0)
            {
                infoString.Append($"{GetDateString()}  ");
            }
            
            if ((_settings.UI.InfoPanel.Elements & KSettings.UISettings.InfoPanelSettings.InfoBarElements.Time) != 0)
            {
                infoString.Append($"{GetTimeString()}  ");
            }
            
            if ((_settings.UI.InfoPanel.Elements & KSettings.UISettings.InfoPanelSettings.InfoBarElements.Battery) != 0 && 
                SystemInfo.batteryStatus != BatteryStatus.Unknown)
            {
                infoString.Append(GetBatteryString());
            }
            
            _infoBarText.SetText(infoString);
            
            infoString.Clear();
        }

        private void AddDefaultElements()
        {
            if ((_settings.UI.InfoPanel.Elements & KSettings.UISettings.InfoPanelSettings.InfoBarElements.InGameTime) != 0)
            {
                AddElement("IN GAME", () =>
                    string.Format("{0}", TimeSpan.FromSeconds(Time.realtimeSinceStartup).ToString("hh':'mm':'ss")));
            }
            
            if ((_settings.UI.InfoPanel.Elements & KSettings.UISettings.InfoPanelSettings.InfoBarElements.MemoryUsage) != 0)
            {
                AddElement("MEMORY", () =>
                    string.Format("{0} MB", (Profiler.GetTotalAllocatedMemoryLong() / 1_048_576D).ToString("0.00")));
            }
        }

        #region Info Bar Elements

        private static string GetDateString() => DateTime.Now.ToString("d", DateTimeFormatInfo.CurrentInfo);
        private static string GetTimeString() => DateTime.Now.ToString("T", CultureInfo.CurrentCulture);

        private static string GetBatteryString()
        {
            var batteryLevel = (byte)(100 * SystemInfo.batteryLevel);
            var batterySprite = "1";
            
            if (SystemInfo.batteryStatus == BatteryStatus.Charging)
            {
                batterySprite = "5";
            }
            else if (batteryLevel < 10)    batterySprite = "0";
            else if (batteryLevel < 25)    batterySprite = "1";
            else if (batteryLevel < 50)    batterySprite = "2";
            else if (batteryLevel < 75)    batterySprite = "3";
            else if (batteryLevel <= 100)  batterySprite = "4";
            
            return $"<sprite={batterySprite}>{batteryLevel.ToString()}%";
        }

        #endregion
        
        private void OnThemeChanged(Theme theme)
        {
            _labelColorHex = KBootSettings.ThemeDatabase.CurrentTheme.TryGetBinder<Graphic_ColorBinder>(_labelColorKey, out var binder) 
                ? ColorUtility.ToHtmlStringRGBA(binder.Color) 
                : "BCBCBC";
        }
    }
}