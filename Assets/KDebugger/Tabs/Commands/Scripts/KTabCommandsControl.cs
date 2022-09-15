using System.Collections.Generic;
using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using UnityEngine;

namespace Kato.KDebugger.Tabs.Commands
{
    public sealed class KTabCommandsControl : KTabControl
    {
        [SerializeField] private RectTransform _cmdBlocksContainer;
        
        private KCmdBlock _cmdBlockPrefab;

        private readonly Dictionary<string, KCmdBlock> _blocks = new Dictionary<string, KCmdBlock>();

        public const string TabId = "kdebugger.commands";

        public override string Id => TabId;

        public void ShowCmdBlock(string title)
        {
            title = title.ToLower();

            if (!_blocks.ContainsKey(title)) return;

            _blocks[title].gameObject.SetActive(true);
        }

        public void HideCmdBlock(string title)
        {
            title = title.ToLower();

            if (!_blocks.ContainsKey(title)) return;

            _blocks[title].gameObject.SetActive(false);
        }

        public void AddCmdEntry(KCmdEntry entry)
        {
            var block = _blocks.ContainsKey(entry.Category)
                ? _blocks[entry.Category]
                : CreateCmdBlock(entry.Category);

            block.AddCmdEntry(entry);
        }

        public void RemoveCmdEntry(KCmdEntry entry)
        {
            if (_blocks.ContainsKey(entry.Category)) return;

            _blocks[entry.Category].RemoveCmdEntry(entry);
        }

        private KCmdBlock CreateCmdBlock(string category)
        {
            if (_blocks.ContainsKey(category.ToLower())) return null;

            _cmdBlockPrefab ??= Resources.Load<KCmdBlock>(KTabCommandsConst.CmdBlockPath);

            var cmdBlock = Instantiate(_cmdBlockPrefab, _cmdBlocksContainer, false);

            cmdBlock.Setup(category);
            cmdBlock.name = category.ToUpper();

            _blocks.Add(category.ToLower(), cmdBlock);

            return cmdBlock;
        }
    }

    public static partial class KDebugExtension
    {
        public static KTabCommandsControl Commands(this KDebug debug)
        {
            return debug.GetTabControl<KTabCommandsControl>(KTabCommandsControl.TabId);
        }
    }
}