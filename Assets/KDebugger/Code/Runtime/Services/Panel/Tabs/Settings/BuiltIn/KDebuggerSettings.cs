using System.Linq;
using KDebugger.Core.Components;
using KDebugger.Services.Settings;
using KDebugger.Services.Styling;
using UnityEngine;

namespace KDebugger.Services.Panel.Tabs.Settings.BuiltIn
{
    internal static class KDebuggerSettings
    {
        public const string FEATURES_GROUP = "Features";
        public const string KDEBUGGER_GROUP = "KDebugger";
        
        private static bool _showWireframes;
        
        public static void Install(SettingsTab.TabAPI tabAPI, KSettings settings, ThemeDatabase themeDatabase)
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
            
            tabAPI.Parameters.AddDropdown(KDEBUGGER_GROUP, "Theme",
                () => themeDatabase.CurrentTheme.Name,
                value => themeDatabase.TrySetTheme(value),
                themeDatabase.Themes.Select(t => t.name));
            
            tabAPI.CollapseGroup(KDEBUGGER_GROUP);
        }
    }
}