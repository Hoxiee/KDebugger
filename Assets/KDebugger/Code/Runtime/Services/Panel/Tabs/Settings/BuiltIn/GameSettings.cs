using KDebugger.Core.Components;
using UnityEngine;

namespace KDebugger.Services.Panel.Tabs.Settings.BuiltIn
{
    internal static class GameSettings
    {
        public const string FEATURES_GROUP = "Features";
        
        private static bool _showWireframes;
        
        public static void Install_Features(SettingsTab.TabAPI tabAPI)
        {
#if UNITY_STANDALONE
            tabAPI.Parameters.Add(FEATURES_GROUP, "Show Wireframes",
                () => _showWireframes,
                value =>
                {
                    var camera = Camera.main;

                    if (value)
                    {
                        if (camera != null)
                        {
                            camera.gameObject.AddComponent<ShowWireframe>();
                        }
                    }
                    else
                    {
                        if (camera != null)
                        {
                            if (camera.gameObject.TryGetComponent<ShowWireframe>(out var component))
                            {
                                Object.Destroy(component);
                            }
                        }
                    }

                    _showWireframes = value;
                });
#endif
        }
    }
}