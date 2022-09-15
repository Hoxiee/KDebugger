using System;
using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger.Runtime.UI.Components
{
    [ExecuteInEditMode]
    [AddComponentMenu("KDebugger/UI/K Responsive Resize Width")]
    public sealed class KResponsiveResizeWidth : KResponsive
    {
        [field: SerializeField]
        public Element[] Elements { get; private set; } = new Element[0];
        
        protected override void Refresh()
        {
            foreach (var element in Elements)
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
            [field: SerializeField]
            public SizeDefinition[] SizeDefinitions { get; private set; }
            
            [field: SerializeField]
            public RectTransform Target { get; private set; }

            [Serializable]
            public struct SizeDefinition
            {
                [field: SerializeField]
                public float Width { get; private set; }
                
                [field: SerializeField]
                public float Threshold { get; private set; }
            }
        }
    }
}