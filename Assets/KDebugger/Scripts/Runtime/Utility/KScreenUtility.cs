using UnityEngine;

namespace KDebugger.Utility
{
    public static class KScreenUtility
    {
        public static bool IsPortrait() => Screen.height > Screen.width;
        public static bool IsLandscape() => Screen.width > Screen.height;
    }
}