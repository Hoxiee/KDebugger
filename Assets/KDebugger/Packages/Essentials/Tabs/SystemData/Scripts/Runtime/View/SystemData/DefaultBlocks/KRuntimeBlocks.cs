using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KDebugger.Packages.Essentials.Tabs.SystemData.View.SystemData.DefaultBlocks
{
    public sealed class KRuntimeBlocks
    {
        private int _sortOrder;

        public KRuntimeBlocks(KTabSystemControl tab)
        {
            _sortOrder = tab.Settings.DefaultSortOrder + 200;
            
            tab.AddLabel("Runtime", _sortOrder++);
            
            _sortOrder += 10;

            Setup_Game(tab);
        }

        private void Setup_Game(KTabSystemControl tab)
        {
            tab.AddInfoBlock("Game", new[]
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
    }
}