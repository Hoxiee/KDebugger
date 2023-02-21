using System;
using UnityEngine;

namespace KDebugger.Utility
{
    public static class KScreenUtility
    {
        public static float PollingTime { get; private set; } = 0.2f;
        
        public static event Action<Resolution> ResolutionChanged;
        public static event Action<ScreenOrientation> OrientationChanged;
        
        public static ScreenOrientation CurrentOrientation => IsLandscape ? ScreenOrientation.Landscape : ScreenOrientation.Portrait;
        public static bool IsLandscape => Screen.width > Screen.height;
        public static bool IsPortrait => Screen.height > Screen.width;
        
        private static float _elapsedTime;
        private static Resolution _lastResolution;
        private static ScreenOrientation _lastOrientation;
        
        static KScreenUtility()
        {
            KUpdateUtility.AddUpdateEvent(UpdateEventType.Update, Update);
        }

        public static void SetPollingTime(float value)
        {
            _elapsedTime = 0;
            
            PollingTime = value < 0 ? 0 : value;
        }
        
        private static void Update()
        {
            _elapsedTime += Time.unscaledDeltaTime;

            if (!(_elapsedTime >= PollingTime)) return;

            _elapsedTime -= PollingTime;
            
            // Orientation
            {
                var orientation = IsPortrait ? ScreenOrientation.Portrait : ScreenOrientation.Landscape;
                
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
        
        public enum ScreenOrientation
        {
            Landscape,
            Portrait,
        }
    }
}