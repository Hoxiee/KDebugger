using System.Linq;
using KDebugger.Services.Settings;
using KDebugger.Services.Styling;

namespace KDebugger.Tabs.Settings.BuiltIn
{
    internal static class KDebuggerSettings
    {
        public const string KDEBUGGER_GROUP = "KDebugger";
        
        private static bool _showWireframes;
        
        public static void Install(SettingsTab.TabAPI tabAPI, KSettings settings, ThemeDatabase themeDatabase)
        {
            tabAPI.Parameters.AddAction(KDEBUGGER_GROUP, "Dispose Panel", KDebug.Dispose);
            
            tabAPI.Parameters.AddDropdown(KDEBUGGER_GROUP, "Theme",
                () => themeDatabase.CurrentTheme.Name,
                value => themeDatabase.TrySetTheme(value),
                themeDatabase.Themes.Select(t => t.Name));
            
            tabAPI.CollapseGroup(KDEBUGGER_GROUP);
        }
    }
}