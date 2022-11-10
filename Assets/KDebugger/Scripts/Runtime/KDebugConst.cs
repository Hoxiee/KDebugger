using System.Globalization;

namespace KDebugger
{
    public static class KDebugConst
    {
        #region General

        internal const string InternalSettingsPath = "KDebugger/Internal/InternalSettings";
        internal const string DebugPanelPath = "KDebugger/Internal/Panel/DebugPanel";
        internal const string TabButtonPath = "KDebugger/Internal/Panel/TabButton";

        internal const string InfoBarLabelColor = "#9A9A9A";

        public static readonly NumberFormatInfo NumberFormat = new NumberFormatInfo
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = " ",
        };

        #endregion
    }
}