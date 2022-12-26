using System;
using System.Collections.Generic;
using KDebugger.Systems.TabSystem;
using KDebugger.Tabs.SystemData;
using KDebugger.Tabs.SystemData.Blocks;
using KDebugger.Tabs.SystemData.View.SystemData;
using UnityEngine;

namespace KDebugger.Tabs.SystemData
{
    public sealed class KTabSystemControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();

        [Header("Views")]
        [SerializeField] private KSystemView _system;

        public TabSettings Settings => _settings;

        public const string TabId = "kdebugger.system";

        public override string Id => TabId;

        protected override void OnTabInit()
        {
            _system.SetupDefaultInfoBlocks();
        }

        protected override void OnTabEnter()
        {
            _system.RefreshAllInfoBlocks();
        }

        public void ShowInfoBlock(string category)
        {
            _system.ShowInfoBlock(category);
        }

        public void HideInfoBlock(string category)
        {
            _system.HideInfoBlock(category);
        }

        public void AddLabel(string title, int sortOrder = -1)
        {
            _system.AddLabel(title, sortOrder);
        }

        public void RemoveLabel(string title)
        {
            _system.RemoveLabel(title);
        }

        public KInfoBlock AddInfoBlock(string category, IList<KInfoEntry> infoEntries, int sortOrder = -1, float refreshTime = -1)
        {
            return _system.AddInfoBlock(category, infoEntries, sortOrder, refreshTime);
        }

        public void RemoveInfoBlock(string category)
        {
            _system.RemoveInfoBlock(category);
        }

        public void RefreshInfoBlock(string category)
        {
            _system.RefreshInfoBlock(category);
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

public static class KTabSystemControlExtension
{
    public static KTabSystemControl GetSystem(this KDebug.KDebugPanelTabs _)
    {
        return KDebug.DebugPanel.TabController.GetTabControl<KTabSystemControl>(KTabSystemControl.TabId);
    }
}