using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KDebugger.Tabs.SystemData.Block.BuiltIn
{
    public static class RuntimeDataBlocks
    {
        private static SystemTab.TabAPI _tab;
        private static int _sortIndex;
        
        public static void Install(SystemTab.TabAPI tabAPI, int sortIndexModifier)
        {
            _tab = tabAPI;
            _sortIndex = _tab.TabSettings.DefaultSortIndex + sortIndexModifier;
            
            _tab.AddLabel("Runtime", _sortIndex++);
            
            _sortIndex += 10;

            Setup_Game();
        }
        
        private static void Setup_Game()
        {
            _tab.AddTextBlock("Game", new[]
            {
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