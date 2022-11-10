using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Systems.TabSystem;
using KDebugger.Tabs.SystemData;
using KDebugger.Tabs.SystemData.Blocks;
using KDebugger.Tabs.SystemData.DefaultBlocks;
using KDebugger.Utility.Extensions;
using UnityEngine;

namespace KDebugger.Tabs.SystemData
{
    public sealed class KTabSystemControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();

        [Header("Prefabs")]
        [SerializeField] private RectTransform _pinAreaPrefab;
        [SerializeField] private KLabelBlock _labelPrefab;
        [SerializeField] private KInfoBlock _infoBlockPrefab;

        [Header("References")]
        [SerializeField] private RectTransform _infoBlocksContainer;

        public TabSettings Settings => _settings;

        public const string TabId = "kdebugger.system";

        public override string Id => TabId;

        private List<KBlockBase> AllBlocks => new List<KBlockBase>()
            .Concat(_labelBlocks.Values)
            .Concat(_infoBlocks.Values)
            .ToList();

        private readonly Dictionary<string, KInfoBlock> _infoBlocks = new Dictionary<string, KInfoBlock>();
        private readonly Dictionary<string, KLabelBlock> _labelBlocks = new Dictionary<string, KLabelBlock>();

        private RectTransform _pinContainer;

        private void OnDestroy()
        {
            if (_pinContainer) Destroy(_pinContainer.gameObject);
        }

        protected override void OnTabInit()
        {
            SetupDefaultInfoBlocks();
        }

        protected override void OnTabEnter()
        {
            foreach (var block in _infoBlocks)
            {
                block.Value.Refresh();
            }
        }

        public void ShowInfoBlock(string category)
        {
            if (!_infoBlocks.ContainsKey(category.ToLower())) return;

            _infoBlocks[category].gameObject.SetActive(true);
        }

        public void HideInfoBlock(string category)
        {
            if (!_infoBlocks.ContainsKey(category.ToLower())) return;

            _infoBlocks[category].gameObject.SetActive(false);
        }

        public void AddLabel(string title, int sortOrder = -1)
        {
            if (_labelBlocks.ContainsKey(title.ToLower())) return;
            
            var label = Instantiate(_labelPrefab, _infoBlocksContainer, false);
            
            label.Setup(title, sortOrder);
            
            _labelBlocks.Add(title.ToLower(), label);
            
            SortBlocks();
        }

        public void RemoveLabel(string title)
        {
            if (!_labelBlocks.ContainsKey(title.ToLower())) return;

            Destroy(_labelBlocks[title].gameObject);

            _labelBlocks.Remove(title);

            SortBlocks();
        }

        public KInfoBlock AddInfoBlock(string category, IList<KInfoEntry> infoEntries, int sortOrder = -1, float refreshTime = -1)
        {
            var categoryKey = category.ToLower();
            
            if (_infoBlocks.ContainsKey(categoryKey)) return _infoBlocks[categoryKey];

            if (!_pinContainer)
            {
                var container = Instantiate(_pinAreaPrefab, KDebug.Container, true);

                _pinContainer = container.GetChild(0) as RectTransform;

                _pinContainer.SetAnchor(AnchorPresets.StretchAll);
            }

            var infoBlock = Instantiate(_infoBlockPrefab, _infoBlocksContainer, false);

            infoBlock.Setup(category, infoEntries, sortOrder, refreshTime);
            infoBlock.SetPinContainer(_pinContainer);

            _infoBlocks.Add(categoryKey, infoBlock);

            SortBlocks();

            return _infoBlocks[categoryKey];
        }

        public void RemoveInfoBlock(string category)
        {
            var categoryKey = category.ToLower();
            
            if (!_infoBlocks.ContainsKey(categoryKey)) return;

            Destroy(_infoBlocks[categoryKey].gameObject);

            _infoBlocks.Remove(categoryKey);

            SortBlocks();
        }

        public void RefreshInfoBlock(string category)
        {
            if (_infoBlocks.ContainsKey(category))
            {
                _infoBlocks[category].Refresh();
            }
        }

        public void RefreshAllInfoBlocks()
        {
            foreach (var block in _infoBlocks)
            {
                block.Value.Refresh();
            }
        }

        private void SetupDefaultInfoBlocks()
        {
            if (Settings.InfoBlocks == DefaultInfoBlocks.None) return;

            if ((Settings.InfoBlocks & DefaultInfoBlocks.Counters) != 0)
            {
                var counterBlocks = new KCountersBlocks(this);
            }

            if ((Settings.InfoBlocks & DefaultInfoBlocks.Runtime) != 0)
            {
                var runtimeBlocks = new KRuntimeBlocks(this);
            }

            if ((Settings.InfoBlocks & DefaultInfoBlocks.Profiling) != 0)
            {
                var profilingBlocks = new KProfilingBlocks(this);
            }

            if ((Settings.InfoBlocks & DefaultInfoBlocks.SystemAndHardware) != 0)
            {
                var systemAndHardwareBlocks = new KSystemAndHardwareBlocks(this);
            }

            if ((Settings.InfoBlocks & DefaultInfoBlocks.Features) != 0)
            {
                var featuresBlocks = new KFeaturesBlocks(this);
            }

            SortBlocks();
        }

        private void SortBlocks()
        {
            var blocks = AllBlocks;

            blocks.Sort((block1, block2) => block1.SortIndex.CompareTo(block2.SortIndex));

            for (var i = 0; i < blocks.Count; i++)
            {
                blocks[i].transform.SetSiblingIndex(i);
            }
        }

        [Serializable]
        public class TabSettings : KTabSettings
        {
            [SerializeField] private int _defaultSortOrder = 1000;
            [SerializeField] private DefaultInfoBlocks _infoBlocks = (DefaultInfoBlocks) uint.MaxValue;

            [Header("Visual")]
            [SerializeField] private bool _pinnedStrict;
            [SerializeField, Range(0, 255)] private float _pinnedNormalAlpha;
            [SerializeField, Range(0, 255)] private float _pinnedLockedAlpha;

            public int DefaultSortOrder => _defaultSortOrder;
            public DefaultInfoBlocks InfoBlocks => _infoBlocks;
            public bool PinnedStrict => _pinnedStrict;
            public float PinnedNormalAlpha => _pinnedNormalAlpha;
            public float PinnedLockedAlpha => _pinnedLockedAlpha;
        }

        [Flags]
        public enum DefaultInfoBlocks : uint
        {
            None = 0,
            Counters = 1,
            Runtime = 1 << 1,
            Profiling = 1 << 2,
            SystemAndHardware = 1 << 3,
            Features = 1 << 4,
        }
    }
}

public static partial class KDebugTabExtension
{
    public static KTabSystemControl GetSystem(this KDebug.KDebugPanelTabs _)
    {
        return KDebug.DebugPanel.TabController.GetTabControl<KTabSystemControl>(KTabSystemControl.TabId);
    }
}