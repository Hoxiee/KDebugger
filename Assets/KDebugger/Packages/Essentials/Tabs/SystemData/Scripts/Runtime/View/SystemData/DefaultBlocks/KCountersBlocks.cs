using KDebugger.Extra;

namespace KDebugger.Packages.Essentials.Tabs.SystemData.View.SystemData.DefaultBlocks
{
    public sealed class KCountersBlocks
    {
        private int _sortOrder;
        
        public KCountersBlocks(KTabSystemControl tab)
        {
            _sortOrder = tab.Settings.DefaultSortOrder + 100;
        
            tab.AddLabel("Counters", _sortOrder++);

            _sortOrder += 10;

            Setup_FpsCounter(tab);
        }
        
        private void Setup_FpsCounter(KTabSystemControl tab)
        {
            tab.AddInfoBlock("__Counter_Fps", new[]
            {
                KInfoEntry.Field("FPS", () => KFrameRateCounter.GetFormattedValue())
            }, _sortOrder++, 0.1f);
        }
    }
}