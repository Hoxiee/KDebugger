using System;
using System.Collections.Generic;
using KDebugger.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.UI.Components.Responsive
{
    [AddComponentMenu("KDebugger/Responsive/K Responsive Resize (Use Orientation)")]
    public sealed class KResponsiveResizeUseOrientation : KResponsive
    {
        #if UNITY_2019
        [NaughtyAttributes.ReorderableList]
        #endif
        [SerializeField] private Element[] _landscape = new Element[0];
        [Space]
        #if UNITY_2019
        [NaughtyAttributes.ReorderableList]
        #endif
        [SerializeField] private Element[] _portrait = new Element[0];

        protected override void Refresh()
        {
            var isLandscape = KScreenUtility.IsLandscape();
            var isPortrait = KScreenUtility.IsPortrait();

            Resize(_landscape, isLandscape);
            Resize(_portrait, isPortrait);
        }

        private void Resize(IEnumerable<Element> elements, bool condition)
        {
            if (!condition) return;

            foreach (var element in elements)
            {
                if (!element.Target) continue;
                
                if (element.Target.TryGetComponent<LayoutElement>(out var layoutElement))
                {
                    if (element.Width > 0)
                    {
                        layoutElement.minWidth = element.Width;
                        layoutElement.preferredWidth = element.Width;
                    }

                    if (element.Height > 0)
                    {
                        layoutElement.minHeight = element.Height;
                        layoutElement.preferredHeight = element.Height;
                    }
                }
                else
                {
                    if (element.Width > 0)
                    {
                        element.Target.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, element.Width);
                    }

                    if (element.Height > 0)
                    {
                        element.Target.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, element.Height);
                    }
                }
            }
        }
        
        [Serializable]
        public struct Element
        {
            [SerializeField] private RectTransform _target;
            [SerializeField] private float _width;
            [SerializeField] private float _height;

            public RectTransform Target => _target;
            public float Width => _width;
            public float Height => _height;
        }
    }
}
