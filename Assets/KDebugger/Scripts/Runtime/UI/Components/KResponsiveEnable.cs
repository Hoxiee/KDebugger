using System;
using UnityEngine;

namespace Kato.KDebugger.Runtime.UI.Components
{
    [ExecuteInEditMode]
    [AddComponentMenu("KDebugger/UI/K Responsive Enable")]
    public sealed class KResponsiveEnable : KResponsive
    {
        #if UNITY_2019
        [NaughtyAttributes.ReorderableList]
        #endif
        [SerializeField] private Entry[] _entries = new Entry[0];

        protected override void Refresh()
        {
            foreach (var entry in _entries)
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
            [SerializeField] private Behaviour[] _components;
            [SerializeField] private GameObject[] _gameObjects;
            [Space]
            [SerializeField] private EnableModes _enableMode;
            [SerializeField] private float _thresholdHeight;
            [SerializeField] private float _thresholdWidth;

            
            public Behaviour[] Components => _components;
            public GameObject[] GameObjects => _gameObjects;
            
            public EnableModes EnableMode => _enableMode;
            public float ThresholdHeight => _thresholdHeight;
            public float ThresholdWidth => _thresholdWidth;
        }
        
        public enum EnableModes
        {
            Above,
            Below,
        }
    }
}