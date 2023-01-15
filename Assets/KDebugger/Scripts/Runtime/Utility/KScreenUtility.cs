using System;
using UnityEngine;

namespace KDebugger.Utility
{
    public static class KScreenUtility
    {
        public static float PollingTime = 0.2f;
        
        public static event Action<Resolution> ResolutionChanged;
        public static event Action<Orientation> OrientationChanged;
        
        public static bool IsPortrait => Screen.height > Screen.width;
        public static bool IsLandscape => Screen.width > Screen.height;

        private static float _elapsedTime;
        private static Resolution _lastResolution;
        private static Orientation _lastOrientation;
        
        static KScreenUtility()
        {
            KUpdateUtility.AddUpdateEvent(UpdateEventType.Update, Update);
        }
        
        private static void Update()
        {
            _elapsedTime += Time.unscaledDeltaTime;

            if (!(_elapsedTime >= PollingTime)) return;

            _elapsedTime -= PollingTime;
            
            // Orientation
            {
                var orientation = IsPortrait ? Orientation.Portrait : Orientation.Landscape;
                
                if (orientation == _lastOrientation) return;
                
                _lastOrientation = orientation;
                
                OrientationChanged?.Invoke(orientation);
            }

            // Resolution
            {
                var resolution = Screen.currentResolution;
                
                if (resolution.ToString() == _lastResolution.ToString()) return;
                
                _lastResolution = resolution;
                
                ResolutionChanged?.Invoke(resolution);
            }
        }
        
        public enum Orientation
        {
            Portrait,
            Landscape,
        }
    }
}