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
            
            Enable(_landscape, isLandscape);
            Enable(_portrait, isPortrait);
        }
        
        private void Enable(Entry entry, bool condition)
        {
            if (entry.GameObjects != null)
            {
                foreach (var obj in entry.GameObjects)
                {
                    if (obj) obj.SetActive(condition);
                }
            }
            
            if (entry.Components != null)
            {
                foreach (var component in entry.Components)
                {
                    if (component) component.enabled = condition;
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
