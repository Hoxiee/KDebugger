using System.Collections.Generic;
using System.Linq;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Tabs;
using KDebugger.Tabs.SystemData.Block;
using KDebugger.Tabs.SystemData.Block.BuiltIn;
using KDebugger.Tabs.SystemData.Block.Contents.Base;
using UnityEngine;

namespace KDebugger.Tabs.SystemData.Main
{
    [DeclareFoldoutGroup("Prefabs", Expanded = true)]
    [DeclareFoldoutGroup("Components", Expanded = true)]
    internal sealed class SystemTabMainView : DebugTabView<SystemTab>
    {
        [GroupNext("Prefabs")]
        [SerializeField] private DataBlockContentBase[] _blockContentPrefabs;
        
        [GroupNext("Components")]
        [SerializeField] private RectTransform _blockContainer;
        
        private readonly Dictionary<string, LabelBlock> _labelBlocks = new Dictionary<string, LabelBlock>();
        private readonly Dictionary<string, DebugDataBlock> _dataBlocks = new Dictionary<string, DebugDataBlock>();
        
        private List<DebugBlock> _allBlocks;
        
        private List<DebugBlock> AllBlocks
        {
            get
            {
                var blockAmount = _dataBlocks.Count + _labelBlocks.Count;
                
                if (_allBlocks == null || _allBlocks.Count != blockAmount)
                {
                    _allBlocks = new List<DebugBlock>(blockAmount);
                    
                    _allBlocks.AddRange(_labelBlocks.Values);
                    _allBlocks.AddRange(_dataBlocks.Values);
                }

                return _allBlocks;
            }
        }

        protected override void OnSetup()
        {
            if (Tab.API.TabSettings.InfoBlocks != SystemTab.TabSettings.BuiltInInfoBlocks.None)
            {
                InstallBuiltInBlocks();
            }
        }
        
        protected override void Dispose()
        {
        }
        
        public override void Refresh()
        {
            foreach (var block in _dataBlocks)
            {
                block.Value.RefreshContent();
            }
        }

        public void Refresh(string blockName)
        {
            if (_dataBlocks.TryGetValue(blockName, out var block))
            {
                block.RefreshContent();
            }
        }
        
        public (DebugDataBlock, T) CreateDataBlock<T>(string title, bool hideTitle = false, bool canAttachOnScreen = true, 
            int sortIndex = -1, float refreshTime = -1) 
            where T : DataBlockContentBase
        {
            var contentPrefab = _blockContentPrefabs.FirstOrDefault(b => b.GetType() == typeof(T)) as T;

            if (!contentPrefab) return (null, null);

            var block = Instantiate(Tab.DataBlockPrefab, _blockContainer);

            block.SetupBlock(title, hideTitle, canAttachOnScreen, sortIndex);
            
            var content = block.CreateContent(contentPrefab, refreshTime);

            _dataBlocks.Add(title.ToLower(), block);

            SortBlocks();

            return (block, content);
        }
        
        public void AddLabel(string text, int sortIndex = -1)
        {
            if (_labelBlocks.ContainsKey(text.ToLower())) return;
            
            var label = Instantiate(Tab.LabelBlockPrefab, _blockContainer);
            
            label.Setup(text, sortIndex);
            
            _labelBlocks.Add(text.ToLower(), label);

            SortBlocks();
        }
        
        public void RemoveBlock(string blockName)
        {
            blockName = blockName.ToLower();

            if (_labelBlocks.TryGetValue(blockName, out var label))
            {
                Destroy(label.gameObject);

                _labelBlocks.Remove(blockName);
                
                SortBlocks();
                
                return;
            }
            
            if (!_dataBlocks.TryGetValue(blockName, out var block)) return;
            
            Destroy(block.gameObject);
            
            _dataBlocks.Remove(blockName);
            
            SortBlocks();
        }
        
        public void ShowBlock(string blockName)
        {
            blockName = blockName.ToLower();
            
            if (!_dataBlocks.TryGetValue(blockName, out var block)) return;
            
            block.gameObject.SetActive(true);
        }
        
        public void HideBlock(string blockName)
        {
            blockName = blockName.ToLower();
            
            if (!_dataBlocks.TryGetValue(blockName, out var block)) return;
            
            block.gameObject.SetActive(false);
        }
        
        internal void InstallBuiltInBlocks()
        {
            if ((Tab.API.TabSettings.InfoBlocks & SystemTab.TabSettings.BuiltInInfoBlocks.Runtime) != 0)
            {
                RuntimeDataBlocks.Install(Tab.API, 100);
            }
            
            if ((Tab.API.TabSettings.InfoBlocks & SystemTab.TabSettings.BuiltInInfoBlocks.Profiling) != 0)
            {
                ProfilingDataBlocks.Install(Tab.API, 200);
            }
            
            if ((Tab.API.TabSettings.InfoBlocks & SystemTab.TabSettings.BuiltInInfoBlocks.SystemAndHardware) != 0)
            {
                SystemAndHardwareDataBlocks.Install(Tab.API, 300);
            }
            
            if ((Tab.API.TabSettings.InfoBlocks & SystemTab.TabSettings.BuiltInInfoBlocks.Features) != 0)
            {
                FeaturesDataBlocks.Install(Tab.API, 400);
            }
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
    }
}