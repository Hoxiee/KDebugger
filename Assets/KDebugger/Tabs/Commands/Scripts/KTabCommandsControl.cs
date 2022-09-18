using System.Collections.Generic;
using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using UnityEngine;

namespace Kato.KDebugger.Tabs.Commands
{
    public sealed class KTabCommandsControl : KTabControl
    {
        [SerializeField] private RectTransform _cmdBlocksContainer;
        
        private KCmdGroup _cmdGroupPrefab;

        private readonly Dictionary<string, KCmdGroup> _blocks = new Dictionary<string, KCmdGroup>();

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
            var block = _blocks.ContainsKey(entry.Group)
                ? _blocks[entry.Group]
                : CreateCmdBlock(entry.Group);

            block.AddCmdEntry(entry);
        }

        public void RemoveCmdEntry(KCmdEntry entry)
        {
            if (_blocks.ContainsKey(entry.Group)) return;

            _blocks[entry.Group].RemoveCmdEntry(entry);
        }

        private KCmdGroup CreateCmdBlock(string category)
        {
            if (_blocks.ContainsKey(category.ToLower())) return null;

            _cmdGroupPrefab ??= Resources.Load<KCmdGroup>(KTabCommandsConst.CmdBlockPath);

            var cmdBlock = Instantiate(_cmdGroupPrefab, _cmdBlocksContainer, false);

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