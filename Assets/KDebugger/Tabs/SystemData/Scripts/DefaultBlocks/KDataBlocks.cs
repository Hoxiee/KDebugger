using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KDebugger.Tabs.SystemData.DefaultBlocks
{
    public sealed class KDataBlocks
    {
        private int _sortOrder = KDebug.Tabs.GetSystem().Settings.DefaultSortOrder;
        
        public KDataBlocks()
        {
            var tab = KDebug.Tabs.GetSystem();

            tab.AddLabel("Data", _sortOrder++);

            Setup_Runtime(tab);
            Setup_Display(tab);
            Setup_Battery(tab);
        }

        private void Setup_Runtime(KTabSystemControl tab)
        {
            tab.AddInfoBlock("Runtime", new[]
            {
                KInfoEntry.Field("Play Time",
                    () => TimeSpan.FromSeconds(Time.unscaledTime).ToString("hh':'mm':'ss")),
                KInfoEntry.Field("Level Play Time",
                    () => TimeSpan.FromSeconds(Time.timeSinceLevelLoad).ToString("hh':'mm':'ss")),
                KInfoEntry.Field("Current Level", () =>
                {
                    var scene = SceneManager.GetActiveScene();

                    return $"{scene.name} ({scene.buildIndex.ToString()})";
                }),
                KInfoEntry.Field("Quality Level", () =>
                {
                    var quality = QualitySettings.GetQualityLevel();

                    return $"{QualitySettings.names[quality]} ({quality.ToString()})";
                })
            }, _sortOrder++, 0.25f);
        }

        private void Setup_Display(KTabSystemControl tab)
        {
            var refreshTime = Application.isMobilePlatform ? 5f : 10f;

            tab.AddInfoBlock("Display", new[]
            {
                KInfoEntry.Field("Resolution", () => $"{Screen.width}x{Screen.height}@{Screen.currentResolution.refreshRate}"),
                KInfoEntry.Field("DPI", () => Screen.dpi),
                KInfoEntry.Field("Fullscreen Mode", () => Screen.fullScreenMode),
                KInfoEntry.Field("Fullscreen", () => Screen.fullScreen),
                KInfoEntry.Field("Orientation", () => Screen.orientation),
            }, _sortOrder++, refreshTime);
        }

        private void Setup_Battery(KTabSystemControl tab)
        {
            tab.AddInfoBlock("Battery", new[]
            {
                KInfoEntry.Field("Status", () => SystemInfo.batteryStatus),
                KInfoEntry.Field("Charge", () => $"{((byte) (SystemInfo.batteryLevel * 100)).ToString()}%"),
            }, _sortOrder++, 10f);
        }
    }
}