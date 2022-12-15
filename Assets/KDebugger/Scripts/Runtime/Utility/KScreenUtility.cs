using System;
using UnityEngine;

namespace KDebugger.Utility
{
    public static class KScreenUtility
    {
        public static event Action<Orientation> OrientationChanged;
        
        public static bool IsPortrait => Screen.height > Screen.width;
        public static bool IsLandscape => Screen.width > Screen.height;
        
        private static Orientation _lastOrientation;
        
        static KScreenUtility()
        {
            KUpdateUtility.AddUpdateEvent(UpdateEventType.Update, Update);
        }
        
        private static void Update()
        {
            var orientation = IsPortrait ? Orientation.Portrait : Orientation.Landscape;
            
            if (orientation == _lastOrientation) return;

            _lastOrientation = orientation;
            
            OrientationChanged?.Invoke(orientation);
        }
        
        public enum Orientation
        {
            Portrait,
            Landscape,
        }
    }
}