using System;
using System.Collections.Generic;
using KDebugger.Utility;
using UnityEngine;

namespace KDebugger.UI.Components.Responsive
{
    [AddComponentMenu("KDebugger/Responsive/K Responsive Swap Container (Use Orientation)")]
    public sealed class KResponsiveSwapContainerUseOrientation : KResponsive
    {
        #if UNITY_2019
        [NaughtyAttributes.ReorderableList]
        #endif
        [SerializeField] private Entry[] _landscape = new Entry[0];
        [Space]
        #if UNITY_2019
        [NaughtyAttributes.ReorderableList]
        #endif
        [SerializeField] private Entry[] _portrait = new Entry[0];

        protected override void Refresh()
        {
            var isLandscape = KScreenUtility.IsLandscape();
            var isPortrait = KScreenUtility.IsPortrait();

            Swap(_landscape, isLandscape);
            Swap(_portrait, isPortrait);
        }

        private void Swap(IEnumerable<Entry> entries, bool condition)
        {
            if (!condition) return;

            foreach (var entry in entries)
            {
                if (!entry.From || !entry.To) continue;
                if (entry.From.childCount == 0) continue;
                
                for (var i = 0; i < entry.From.childCount; i++)
                {
                    entry.From.GetChild(i).SetParent(entry.To);
                }
            }
        }

        [Serializable]
        public struct Entry
        {
            [SerializeField] private RectTransform _from;
            [SerializeField] private RectTransform _to;

            public RectTransform From => _from;
            public RectTransform To => _to;
        }
    }
}