using System;
using KDebugger.Utility;
using UnityEngine;

namespace KDebugger.UI.Components.Responsive
{
    [AddComponentMenu("KDebugger/Responsive/K Responsive Enable")]
    public sealed class KResponsiveEnable : KResponsive
    {
        [Header("General")]
        [SerializeField] private Entry[] _entries = Array.Empty<Entry>();
        [Space]
        [SerializeField] private EntryOrientationBased _landscape;
        [SerializeField] private EntryOrientationBased _portrait;
        
        protected override void Refresh_Default()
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
                }

                foreach (var obj in entry.GameObjects)
                {
                    if (obj) obj.SetActive(enable);
                }

                foreach (var component in entry.Components)
                {
                    if (component) component.enabled = enable;
                }
            }
        }

        protected override void Refresh_UseScreenOrientation(KScreenUtility.ScreenOrientation orientation)
        {
            var isLandscape = orientation == KScreenUtility.ScreenOrientation.Landscape;
            var isPortrait = orientation == KScreenUtility.ScreenOrientation.Portrait;

            foreach (var obj in _landscape.GameObjects)
            {
                if (obj) obj.SetActive(isLandscape);
            }

            foreach (var component in _landscape.Components)
            {
                if (component) component.enabled = isLandscape;
            }

            foreach (var obj in _portrait.GameObjects)
            {
                if (obj) obj.SetActive(isPortrait);
            }

            foreach (var component in _portrait.Components)
            {
                if (component) component.enabled = isPortrait;
            }
        }

        [Serializable]
        public class Entry
        {
            [SerializeField] private Behaviour[] _components = Array.Empty<Behaviour>();
            [SerializeField] private GameObject[] _gameObjects = Array.Empty<GameObject>();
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
        
        [Serializable]
        public class EntryOrientationBased
        {
            [SerializeField] private Behaviour[] _components = Array.Empty<Behaviour>();
            [SerializeField] private GameObject[] _gameObjects = Array.Empty<GameObject>();
            
            public Behaviour[] Components => _components;
            public GameObject[] GameObjects => _gameObjects;
        }
        
        public enum EnableModes
        {
            Above,
            Below,
        }
    }
}