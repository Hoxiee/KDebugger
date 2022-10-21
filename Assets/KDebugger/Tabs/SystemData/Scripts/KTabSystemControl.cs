using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.DebugPanel.TabSystem;
using KDebugger.Tabs.SystemData;
using KDebugger.Tabs.SystemData.DefaultBlocks;
using UnityEngine;

namespace KDebugger.Tabs.SystemData
{
    public sealed class KTabSystemControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();

        [Header("References")]
        [SerializeField] private KInfoBlock _labelInfoBlockPrefab;
        [SerializeField] private KInfoBlock _infoBlockPrefab;

        [Header("Components")]
        [SerializeField] private RectTransform _infoBlocksContainer;

        public TabSettings Settings => _settings;

        public const string TabId = "kdebugger.system";

        public override string Id => TabId;

        private readonly Dictionary<string, KInfoBlock> _blocks = new Dictionary<string, KInfoBlock>();

        protected override void OnTabInit()
        {
            SetupDefaultInfoBlocks();
        }

        protected override void OnTabEnter()
        {
            foreach (var block in _blocks)
            {
                block.Value.Refresh();
            }
        }

        public void ShowInfoBlock(string category)
        {
            if (!_blocks.ContainsKey(category.ToLower())) return;

            _blocks[category].gameObject.SetActive(true);
        }

        public void HideInfoBlock(string category)
        {
            if (!_blocks.ContainsKey(category.ToLower())) return;

            _blocks[category].gameObject.SetActive(false);
        }

        public void AddLabel(string title, int sortOrder = -1)
        {
            if (_blocks.ContainsKey(title.ToLower())) return;
            
            var label = Instantiate(_labelInfoBlockPrefab, _infoBlocksContainer, false);
            
            label.Setup(title, null, sortOrder);
            
            _blocks.Add(title.ToLower(), label);
            
            SortBlocks();
        }

        public void RemoveLabel(string title)
        {
            RemoveInfoBlock(title);
        }

        public void AddInfoBlock(string category, IList<KInfoEntry> infoEntries, int sortOrder = -1, float refreshTime = -1)
        {
            if (_blocks.ContainsKey(category.ToLower())) return;

            var infoBlock = Instantiate(_infoBlockPrefab, _infoBlocksContainer, false);

            infoBlock.Setup(category, infoEntries, sortOrder, refreshTime);

            _blocks.Add(category.ToLower(), infoBlock);

            SortBlocks();
        }

        public void RemoveInfoBlock(string category)
        {
            if (!_blocks.ContainsKey(category.ToLower())) return;

            Destroy(_blocks[category].gameObject);

            _blocks.Remove(category);

            SortBlocks();
        }

        public void RefreshInfoBlock(string category)
        {
            if (_blocks.ContainsKey(category))
            {
                _blocks[category].Refresh();
            }
        }

        public void RefreshAllInfoBlocks()
        {
            foreach (var block in _blocks)
            {
                block.Value.Refresh();
            }
        }

        private void SetupDefaultInfoBlocks()
        {
            if (Settings.InfoBlocks == DefaultInfoBlocks.None) return;

            if ((Settings.InfoBlocks & DefaultInfoBlocks.Data) != 0)
            {
                var dataBlocks = new KDataBlocks();
            }

            if ((Settings.InfoBlocks & DefaultInfoBlocks.Profiling) != 0)
            {
                var profilingBlocks = new KProfilingBlocks();
            }

            if ((Settings.InfoBlocks & DefaultInfoBlocks.SystemAndHardware) != 0)
            {
                var systemAndHardwareBlocks = new KSystemAndHardwareBlocks();
            }

            if ((Settings.InfoBlocks & DefaultInfoBlocks.Features) != 0)
            {
                var featuresBlocks = new KFeaturesBlocks();
            }

            SortBlocks();
        }

        private void SortBlocks()
        {
            var blocks = _blocks.Values.ToList();

            blocks.Sort((block1, block2) => block1.SortIndex.CompareTo(block2.SortIndex));

            for (var i = 0; i < _blocks.Count; i++)
            {
                blocks[i].transform.SetSiblingIndex(i);
            }
        }

        [Serializable]
        public class TabSettings : KTabSettings
        {
            [SerializeField] private int _defaultSortOrder = 1000;
            [SerializeField] private DefaultInfoBlocks _infoBlocks = (DefaultInfoBlocks) uint.MaxValue;

            public int DefaultSortOrder => _defaultSortOrder;
            public DefaultInfoBlocks InfoBlocks => _infoBlocks;
        }

        [Flags]
        public enum DefaultInfoBlocks : uint
        {
            None = 0,
            Data = 1,
            Profiling = 1 << 1,
            SystemAndHardware = 1 << 2,
            Features = 1 << 3,
        }
    }
}

public static partial class KDebugTabExtension
{
    public static KTabSystemControl GetSystem(this KDebug.KDebugPanelTabs _)
    {
        return KDebug.GetTabControl<KTabSystemControl>(KTabSystemControl.TabId);
    }
}