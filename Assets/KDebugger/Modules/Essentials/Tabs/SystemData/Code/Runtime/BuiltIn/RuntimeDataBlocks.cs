using System;
using KDebugger.Services.Statistics;
using KDebugger.Services.Statistics.Stats;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KDebugger.Tabs.SystemData.BuiltIn
{
    internal static class RuntimeDataBlocks
    {
        private static SystemTab.TabAPI _tab;
        private static int _sortIndex;
        
        private static IDebugStatistics _statistics;
        
        public static void Install(SystemTab.TabAPI tabAPI, int sortIndexModifier)
        {
            _tab = tabAPI;
            _sortIndex = _tab.TabSettings.DefaultSortIndex + sortIndexModifier;
            
            _statistics = KDebug.Services.Resolve<IDebugStatistics>();
            
            _tab.AddLabel("Runtime", _sortIndex++);
            
            _sortIndex += 10;

            Setup_Game();
        }
        
        private static void Setup_Game()
        {
            _tab.AddTextBlock("Game", new[]
            {
                // TextDataEntry.Field("FPS",
                //     () => _statistics.GetStat<FpsCounterStat>().Value.ToString()),
                TextDataEntry.Field("Play Time",
                    () => TimeSpan.FromSeconds(Time.unscaledTime).ToString("hh':'mm':'ss")),
                TextDataEntry.Field("Level Play Time",
                    () => TimeSpan.FromSeconds(Time.timeSinceLevelLoad).ToString("hh':'mm':'ss")),
                TextDataEntry.Field("Current Level", () =>
                {
                    var scene = SceneManager.GetActiveScene();

                    return $"{scene.name} ({scene.buildIndex.ToString()})";
                }),
                TextDataEntry.Field("Quality Level", () =>
                {
                    var quality = QualitySettings.GetQualityLevel();

                    return $"{QualitySettings.names[quality]} ({quality.ToString()})";
                })
            }, sortIndex: _sortIndex++, refreshTime: 0.25f);
        }
    }
}