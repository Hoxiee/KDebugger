using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using KDebugger.Core;
using KDebugger.Plugins.ShizoGames.Utilities;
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
        [SerializeField] private string _labelThemeKey;
        
        [Resolve] private KSettings _settings;
        [Resolve] private ThemeDatabase _themeDatabase;
        
        private readonly List<Func<string>> _stringGetters = new List<Func<string>>();
        private TextMeshProUGUI _infoBarText;
        
        private string _labelColor = "9A9A9A";
        
        protected override void Awaked()
        {
            _infoBarText = GetComponent<TextMeshProUGUI>();
            
            _infoBarText.SetText(string.Empty);
            
            if (!_settings.UI.InfoPanel.Enabled)
            {
                _infoBarText.gameObject.SetActive(false);
                
                return;
            }
            
            _themeDatabase.ThemeChanged += OnThemeChanged;
            
            AddDefaultElements();
        }
        
        protected override void Destroyed()
        {
            if (!_settings.UI.InfoPanel.Enabled) return;
            
            _themeDatabase.ThemeChanged -= OnThemeChanged;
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
            
            _stringGetters.Add(() => $"<color=#{_labelColor}>{label.ToUpper()}:</color> {func.Invoke()}");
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
            
            if (_settings.UI.InfoPanel.Elements.Date)
            {
                infoString.Append($"{GetDateString()}  ");
            }
            
            if (_settings.UI.InfoPanel.Elements.Time)
            {
                infoString.Append($"{GetTimeString()}  ");
            }
            
            if (_settings.UI.InfoPanel.Elements.Battery && SystemInfo.batteryStatus != BatteryStatus.Unknown)
            {
                infoString.Append(GetBatteryString());
            }
            
            _infoBarText.SetText(infoString);
            
            infoString.Clear();
        }

        private void AddDefaultElements()
        {
            if (_settings.UI.InfoPanel.Elements.InGameTime)
            {
                AddElement("IN GAME", () => $"{TimeSpan.FromSeconds(Time.realtimeSinceStartup).ToString("hh':'mm':'ss")}");
            }
            
            if (_settings.UI.InfoPanel.Elements.MemoryUsage)
            {
                AddElement("MEMORY", () => $"{(Profiler.GetTotalAllocatedMemoryLong() / 1048576D).ToString("0.00")} MB");
            }
        }

        #region Info Bar Elements

        private static string GetDateString() => DateTime.Now.ToString("d", DateTimeFormatInfo.CurrentInfo);
        private static string GetTimeString() => DateTime.Now.ToString("T", CultureInfo.CurrentCulture);

        private static string GetBatteryString()
        {
            var batteryLevel = (byte) (100 * SystemInfo.batteryLevel);

            string battery;
            if (SystemInfo.batteryStatus == BatteryStatus.Charging)
            {
                battery = "<sprite=5>";
            }
            else
            {
                if (batteryLevel < 10)
                {
                    battery = "<sprite=0>";
                }
                else if (batteryLevel < 25)
                {
                    battery = "<sprite=1>";
                }
                else if (batteryLevel < 50)
                {
                    battery = "<sprite=2>";
                }
                else if (batteryLevel < 75)
                {
                    battery = "<sprite=3>";
                }
                else if (batteryLevel <= 100)
                {
                    battery = "<sprite=4>";
                }
                else
                {
                    battery = "<sprite=1>";
                }
            }

            return $"{battery}{batteryLevel.ToString()}%";
        }
        
        #endregion
        
        private void OnThemeChanged(Theme theme)
        {
            _labelColor = theme.TryGetBinder<Graphic_ColorBinder>(_labelThemeKey, out var binder)
                ? ColorUtility.ToHtmlStringRGB(binder.Color) 
                : "9A9A9A";
        }
    }
}