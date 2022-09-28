using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Kato.KDebugger.Runtime.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.Profiling;

namespace Kato.KDebugger.Runtime.DebugPanel.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TextMeshProUGUI))]
    public sealed class KDebugPanelInfoBar : MonoBehaviour
    {
        private readonly List<Func<string>> _stringGetters = new List<Func<string>>();

        private TextMeshProUGUI _infoBarText;

        private void Awake()
        {
            _infoBarText = GetComponent<TextMeshProUGUI>();
            
            _infoBarText.SetText(string.Empty);

            AddDefaultElements();
        }

        private void OnEnable()
        {
            if (!KSettings.Instance.UI.InfoBar.Enabled) return;
            
            InvokeRepeating(nameof(Refresh), 0, KSettings.Instance.UI.InfoBar.UpdateRate);
        }

        private void OnDisable()
        {
            if (!KSettings.Instance.UI.InfoBar.Enabled) return;
            
            CancelInvoke(nameof(Refresh));
        }

        public void AddElement(string label, Func<string> func)
        {
            _stringGetters.Add(() => $"<color={KDebugConst.InfoBarLabelColor}>{label.ToUpper()}:</color> {func.Invoke()}");
        }

        public void AddElement(Func<string> func)
        {
            _stringGetters.Add(func);
        }

        private void Refresh()
        {
            var infoString = new StringBuilder();
            
            if (KScreenUtility.IsLandscape())
            {
                for (var index = _stringGetters.Count - 1; index >= 0; index--)
                {
                    var str = _stringGetters[index].Invoke();

                    if (string.IsNullOrEmpty(str)) continue;

                    infoString.Append($"{str}  |  ");
                }

                if (KSettings.Instance.UI.InfoBar.Elements.Date)
                {
                    infoString.Append($"{GetDateString()}  ");
                }
            }

            if (KSettings.Instance.UI.InfoBar.Elements.Time)
            {
                infoString.Append($"{GetTimeString()}  ");
            }

            if (KSettings.Instance.UI.InfoBar.Elements.Battery && SystemInfo.batteryStatus != BatteryStatus.Unknown)
            {
                infoString.Append(GetBatteryString());
            }
            
            _infoBarText.SetText(infoString);

            infoString.Clear();
        }

        private void AddDefaultElements()
        {
            if (KSettings.Instance.UI.InfoBar.Elements.Default == DefaultInfoBarElements.None) return;

            if (KSettings.Instance.UI.InfoBar.Elements.Default.HasFlag(DefaultInfoBarElements.InGame))
            {
                AddElement("IN GAME", () => $"{TimeSpan.FromSeconds(Time.realtimeSinceStartup).ToString("hh':'mm':'ss")}");
            }
            
            if (KSettings.Instance.UI.InfoBar.Elements.Default.HasFlag(DefaultInfoBarElements.Memory))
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
                battery = batteryLevel switch
                {
                    >= 0 and < 10 => "<sprite=0>",
                    >= 10 and < 25 => "<sprite=1>",
                    >= 25 and < 50 => "<sprite=2>",
                    >= 50 and < 75 => "<sprite=3>",
                    >= 75 and <= 100 => "<sprite=4>",
                    _ => "<sprite=1>"
                };
            }

            return $"{battery}{batteryLevel.ToString()}%";
        }

        #endregion

        [Flags]
        public enum DefaultInfoBarElements : uint
        {
            None = 0,
            All = uint.MaxValue,
            Memory = 1 << 1,
            InGame = 1 << 2,
        }
    }
}