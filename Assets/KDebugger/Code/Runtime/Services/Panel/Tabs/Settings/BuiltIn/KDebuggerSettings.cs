using System.Linq;
using KDebugger.Services.Settings;
using KDebugger.Services.Styling;

namespace KDebugger.Services.Panel.Tabs.Settings.BuiltIn
{
    internal static class KDebuggerSettings
    {
        public const string KDEBUGGER_GROUP = "KDebugger";
        
        private static KSettings _settings;
        
        public static void Install(SettingsTab.TabAPI tabAPI, ThemeDatabase themeDatabase)
        {
            tabAPI.Parameters.AddDropdown(KDEBUGGER_GROUP, "Theme",
                () => themeDatabase.CurrentTheme.Name,
                value => themeDatabase.TrySetTheme(value),
                themeDatabase.Themes.Select(t => t.name));
            
        }
    }
}