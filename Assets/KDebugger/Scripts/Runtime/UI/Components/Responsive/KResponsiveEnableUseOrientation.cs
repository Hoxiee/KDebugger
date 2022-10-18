using System;
using KDebugger.Utility;
using UnityEngine;

namespace KDebugger.UI.Components.Responsive
{
    [AddComponentMenu("KDebugger/Responsive/K Responsive Enable (Use Orientation)")]
    public sealed class KResponsiveEnableUseOrientation : KResponsive
    {
        [SerializeField] private Entry _landscape;
        [Space]
        [SerializeField] private Entry _portrait;
        
        protected override void Refresh()
        {
            var isLandscape = KScreenUtility.IsLandscape();
            var isPortrait = KScreenUtility.IsPortrait();

            if (_landscape.GameObjects != null)
            {
                foreach (var obj in _landscape.GameObjects)
                {
                    if (obj) obj.SetActive(isLandscape);
                }
            }

            if (_landscape.Components != null)
            {
                foreach (var component in _landscape.Components)
                {
                    if (component) component.enabled = isLandscape;
                }
            }

            if (_portrait.GameObjects != null)
            {
                foreach (var obj in _portrait.GameObjects)
                {
                    if (obj) obj.SetActive(isPortrait);
                }
            }

            if (_portrait.Components != null)
            {
                foreach (var component in _portrait.Components)
                {
                    if (component) component.enabled = isPortrait;
                }
            }
        }
        
        [Serializable]
        public struct Entry
        {
            [SerializeField] private Behaviour[] _components;
            [SerializeField] private GameObject[] _gameObjects;
            
            public Behaviour[] Components => _components;
            public GameObject[] GameObjects => _gameObjects;
        }
    }
}
