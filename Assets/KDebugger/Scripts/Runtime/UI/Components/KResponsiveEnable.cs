using System;
using UnityEngine;

namespace Kato.KDebugger.Runtime.UI.Components
{
    [ExecuteInEditMode]
    [AddComponentMenu("KDebugger/UI/K Responsive Enable")]
    public sealed class KResponsiveEnable : KResponsive
    {
        [field: SerializeField]
        public Entry[] Entries { get; private set; } = new Entry[0];
        
        protected override void Refresh()
        {
            foreach (var entry in Entries)
            {
                var enable = true;

                switch (entry.EnableMode)
                {
                    case EnableModes.Above:
                    {
                        if (entry.ThresholdHeight > 0)
                        {
                            enable = RectTransform.rect.height >= entry.ThresholdHeight;
                        }
                        else if (entry.ThresholdWidth > 0)
                        {
                            enable = RectTransform.rect.width >= entry.ThresholdWidth;
                        }
                        
                        break;
                    }
                    case EnableModes.Below:
                    {
                        if (entry.ThresholdHeight > 0)
                        {
                            enable = RectTransform.rect.height <= entry.ThresholdHeight;
                        }
                        else if (entry.ThresholdWidth > 0)
                        {
                            enable = RectTransform.rect.width <= entry.ThresholdWidth;
                        }
                        
                        break;
                    }
                    default:
                        throw new ArgumentOutOfRangeException();
                }
                
                if (entry.Components != null)
                {
                    foreach (var obj in entry.GameObjects)
                    {
                        if (obj) obj.SetActive(enable);
                    }
                }
                
                if (entry.Components != null)
                {
                    foreach (var component in entry.Components)
                    {
                        if (component) component.enabled = enable;
                    }
                }
            }
        }
        
        [Serializable]
        public struct Entry
        {
            [field: SerializeField]
            public Behaviour[] Components { get; private set; }

            [field: SerializeField]
            public GameObject[] GameObjects { get; private set; }
            
            [field: Space]
            [field: SerializeField]
            public EnableModes EnableMode { get; private set; }
            
            [field: SerializeField]
            public float ThresholdHeight { get; private set; }
            
            [field: SerializeField]
            public float ThresholdWidth { get; private set; }
        }
        
        public enum EnableModes
        {
            Above,
            Below
        }
    }
}