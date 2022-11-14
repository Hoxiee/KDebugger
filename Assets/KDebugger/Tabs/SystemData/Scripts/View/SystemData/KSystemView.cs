using System.Collections.Generic;
using System.Linq;
using KDebugger.Tabs.SystemData.Blocks;
using KDebugger.Tabs.SystemData.View.SystemData.DefaultBlocks;
using KDebugger.Utility.Extensions;
using UnityEngine;

namespace KDebugger.Tabs.SystemData.View.SystemData
{
    [DisallowMultipleComponent]
    public sealed class KSystemView : MonoBehaviour
    {
        [Header("Prefabs")]
        [SerializeField] private RectTransform _pinAreaPrefab;
        [SerializeField] private KLabelBlock _labelPrefab;
        [SerializeField] private KInfoBlock _infoBlockPrefab;

        [Header("References")]
        [SerializeField] private RectTransform _infoBlocksContainer;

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

        internal void SetupDefaultInfoBlocks()
        {
            var tab = KDebug.Tabs.GetSystem();
            var settings = tab.Settings;
            
            if (settings.InfoBlocks == KTabSystemControl.DefaultInfoBlocks.None) return;

            if ((settings.InfoBlocks & KTabSystemControl.DefaultInfoBlocks.Counters) != 0)
            {
                var counterBlocks = new KCountersBlocks(tab);
            }

            if ((settings.InfoBlocks & KTabSystemControl.DefaultInfoBlocks.Runtime) != 0)
            {
                var runtimeBlocks = new KRuntimeBlocks(tab);
            }

            if ((settings.InfoBlocks & KTabSystemControl.DefaultInfoBlocks.Profiling) != 0)
            {
                var profilingBlocks = new KProfilingBlocks(tab);
            }

            if ((settings.InfoBlocks & KTabSystemControl.DefaultInfoBlocks.SystemAndHardware) != 0)
            {
                var systemAndHardwareBlocks = new KSystemAndHardwareBlocks(tab);
            }

            if ((settings.InfoBlocks & KTabSystemControl.DefaultInfoBlocks.Features) != 0)
            {
                var featuresBlocks = new KFeaturesBlocks(tab);
            }

            SortBlocks();
        }

        internal void SortBlocks()
        {
            var blocks = AllBlocks;

            blocks.Sort((block1, block2) => block1.SortIndex.CompareTo(block2.SortIndex));

            for (var i = 0; i < blocks.Count; i++)
            {
                blocks[i].transform.SetSiblingIndex(i);
            }
        }
    }
}