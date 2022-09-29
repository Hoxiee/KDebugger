using System;
using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger.Runtime.UI.Components
{
    [ExecuteInEditMode]
    [AddComponentMenu("KDebugger/UI/K Responsive Resize Width")]
    public sealed class KResponsiveResizeWidth : KResponsive
    {
        #if UNITY_2019
        [NaughtyAttributes.ReorderableList]
        #endif
        [SerializeField] private Element[] _elements = new Element[0];
        
        protected override void Refresh()
        {
            foreach (var element in _elements)
            {
                if (!element.Target) continue;

                var maxWidth = float.MinValue;
                var selectedWidth = -1f;

                foreach (var size in element.SizeDefinitions)
                {
                    if (size.Threshold <= RectTransform.rect.width && size.Threshold > maxWidth)
                    {
                        maxWidth = size.Threshold;
                        selectedWidth = size.Width;
                    }
                }

                if (selectedWidth > 0)
                {
                    element.Target.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, selectedWidth);
                    
                    if (TryGetComponent<LayoutElement>(out var layoutElement))
                    {
                        layoutElement.preferredWidth = selectedWidth;
                    }
                }
            }
        }
        
        [Serializable]
        public struct Element
        {
            #if UNITY_2019
            [NaughtyAttributes.BoxGroup("1")]
            #endif
            [SerializeField] private SizeDefinition[] _sizeDefinitions;
            [SerializeField] private RectTransform _target;
            
            public SizeDefinition[] SizeDefinitions => _sizeDefinitions;
            public RectTransform Target => _target;

            [Serializable]
            public struct SizeDefinition
            {
                [SerializeField] private float _width;
                [SerializeField] private float _threshold;
                
                public float Width => _width;
                public float Threshold => _threshold;
            }
        }
    }
}