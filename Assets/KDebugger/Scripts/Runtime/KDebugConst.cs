using System.Globalization;

namespace KDebugger
{
    public static class KDebugConst
    {
        #region General

        internal const string InternalSettingsPath = "KDebugger/Internal/InternalDebugSettings";
        internal const string DebugPanelPath = "KDebugger/DebugPanel";
        internal const string TabButtonPath = "KDebugger/TabButton";

        internal const string InfoBarLabelColor = "#9A9A9A";

        public static readonly NumberFormatInfo NumberFormat = new NumberFormatInfo
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = " ",
        };

        #endregion
    }
}