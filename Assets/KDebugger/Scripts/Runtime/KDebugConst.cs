using System.Globalization;

namespace KDebugger
{
    public static class KDebugConst
    {
        #region General

        internal const string SettingsPath = "KDebugger/Settings/Default Settings";
        internal const string DebugPanelPath = "KDebugger/DebugPanel";
        internal const string TabButtonPath = "KDebugger/TabButton";

        internal const string InfoBarLabelColor = "#9A9A9A";

        public static readonly CultureInfo UsedCulture = CultureInfo.InvariantCulture;
        
        public static readonly NumberFormatInfo UsedNumberFormat = new NumberFormatInfo
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = " ",
        };

        #endregion
    }
}