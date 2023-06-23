using System.Collections.Generic;
using KDebugger.Addons.Essentials.Tabs.SystemData.Blocks;
using KDebugger.Addons.Essentials.Tabs.SystemData.Blocks.Base;
using KDebugger.Services.Tabs;
using UnityEngine;

namespace KDebugger.Addons.Essentials.Tabs.SystemData.Views.Main
{
    public sealed class SystemTabMainView : DebugTabView
    {
        [SerializeField] private LabelBlock _labelBlockPrefab;
        [SerializeField] private DataBlockText _textDataBlockPrefab;
        [SerializeField] private DataBlockGraph _graphDataBlockPrefab;
        
        private readonly Dictionary<string, DebugDataBlock> _dataBlocks = new Dictionary<string, DebugDataBlock>();
        private readonly Dictionary<string, LabelBlock> _labelBlocks = new Dictionary<string, LabelBlock>();
        
        private List<DebugBlock> _allBlocks;
        
        private List<DebugBlock> AllBlocks
        {
            get
            {
                if (_allBlocks == null || _allBlocks.Count != (_dataBlocks.Count + _labelBlocks.Count))
                {
                    _allBlocks = new List<DebugBlock>();

                    foreach (var block in _labelBlocks.Values)
                    {
                        _allBlocks.Add(block);
                    }

                    foreach (var block in _dataBlocks.Values)
                    {
                        _allBlocks.Add(block);
                    }
                }

                return _allBlocks;
            }
        }

        public override void Setup()
        {
        }
        
        public override void Refresh()
        {
        }
        
        public override void Dispose()
        {
        }
    }
}