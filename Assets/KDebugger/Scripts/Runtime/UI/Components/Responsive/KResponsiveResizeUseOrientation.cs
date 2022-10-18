using System;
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
            
            foreach (var element in _landscape)
            {
                if (isPortrait) break;
                
                if (!element.Target) continue;
                
                element.Target.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, element.Width);
                
                if (TryGetComponent<LayoutElement>(out var layoutElement))
                {
                    layoutElement.preferredWidth = element.Width;
                }
            }
            
            foreach (var element in _portrait)
            {
                if (isLandscape) break;
                
                if (!element.Target) continue;
                
                element.Target.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, element.Width);
                
                if (TryGetComponent<LayoutElement>(out var layoutElement))
                {
                    layoutElement.preferredWidth = element.Width;
                }
            }
        }
        
        [Serializable]
        public struct Element
        {
            [SerializeField] private RectTransform _target;
            [SerializeField] private float _width;

            public RectTransform Target => _target;
            public float Width => _width;
        }
    }
}
