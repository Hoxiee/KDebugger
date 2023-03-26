using System;
using System.Collections.Generic;
using KDebugger;
using KDebugger.Packages.KDebugger.Tabs.SystemData;
using KDebugger.Packages.KDebugger.Tabs.SystemData.Blocks;
using KDebugger.Packages.KDebugger.Tabs.SystemData.View.SystemData;
using KDebugger.Systems.TabSystem;
using UnityEngine;

namespace KDebugger.Packages.KDebugger.Tabs.SystemData
{
    public sealed class KTabSystemControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();

        [Header("Views")]
        [SerializeField] private KSystemView _system;

        public TabSettings Settings => _settings;

        public const string TAB_ID = KDebugConst.TAB_PREFIX + "system";

        public override string Id => TAB_ID;

        protected override void OnTabInit()
        {
            _system.SetupDefaultInfoBlocks();
        }

        protected override void OnTabEnter()
        {
            _system.RefreshAllInfoBlocks();
        }

        public void ShowInfoBlock(string block)
        {
            _system.ShowInfoBlock(block);
        }

        public void HideInfoBlock(string block)
        {
            _system.HideInfoBlock(block);
        }

        public void AddLabel(string text, int sortOrder = -1)
        {
            _system.AddLabel(text, sortOrder);
        }

        public void RemoveLabel(string text)
        {
            _system.RemoveLabel(text);
        }

        public KInfoBlock AddInfoBlock(string title, IList<KInfoEntry> infoEntries, int sortOrder = -1, float refreshTime = -1)
        {
            return _system.AddInfoBlock(title, infoEntries, sortOrder, refreshTime);
        }

        public void RemoveInfoBlock(string title)
        {
            _system.RemoveInfoBlock(title);
        }

        public void RefreshInfoBlock(string title)
        {
            _system.RefreshInfoBlock(title);
        }

        public void RefreshAllInfoBlocks()
        {
            _system.RefreshAllInfoBlocks();
        }

        [Serializable]
        public class TabSettings : KTabSettings
        {
            [SerializeField] private int _defaultSortOrder = 1000;
            [SerializeField] private DefaultInfoBlocks _infoBlocks = (DefaultInfoBlocks) uint.MaxValue;

            [Header("Visual")]
            [SerializeField] private string _infoTitleColor = "#BCBCBC";
            [SerializeField] private string _infoValueColor = "#FFFFFF";
            [Space]
            [SerializeField] private bool _pinnedStrict;
            [SerializeField, Range(0, 255)] private float _pinnedUnlockedAlpha;
            [SerializeField, Range(0, 255)] private float _pinnedLockedAlpha;

            public int DefaultSortOrder => _defaultSortOrder;
            public DefaultInfoBlocks InfoBlocks => _infoBlocks;

            public string InfoTitleColor => _infoTitleColor;
            public string InfoValueColor => _infoValueColor;
            public bool PinnedStrict => _pinnedStrict;
            public float PinnedUnlockedAlpha => _pinnedUnlockedAlpha;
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

public static class KTabSystemControlExtension
{
    public static KTabSystemControl GetSystem(this KDebug.KDebugPanelTabs _)
    {
        return KDebug.DebugPanel.TabController.GetTabControl<KTabSystemControl>(KTabSystemControl.TAB_ID);
    }
}