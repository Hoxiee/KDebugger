using System.Linq;
using KDebugger.Services.Settings;
using KDebugger.Services.Styling;

namespace KDebugger.Services.Panel.Tabs.Settings.BuiltIn
{
    internal static class KDebuggerSettings
    {
        public const string KDEBUGGER_GROUP = "KDebugger";
        
        public static void Install(SettingsTab.TabAPI tabAPI, KSettings settings, ThemeDatabase themeDatabase)
        {
            tabAPI.Parameters.AddTitle(KDEBUGGER_GROUP, "[ VISUAL ]");
            
            tabAPI.Parameters.AddDropdown(KDEBUGGER_GROUP, "Theme",
                () => themeDatabase.CurrentTheme.Name,
                value => themeDatabase.TrySetTheme(value),
                themeDatabase.Themes.Select(t => t.name));
            
            tabAPI.CollapseGroup(KDEBUGGER_GROUP);
        }
    }
}