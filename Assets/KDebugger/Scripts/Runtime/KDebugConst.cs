using System.Globalization;

namespace KDebugger
{
    public static class KDebugConst
    {
        #region General

        internal const string TabPrefix = "kdebugger.";
        internal const string ControlBarTabPrefix = "kdebugger.control_bar.";

        internal const string InternalSettingsPath = "KDebugger/Internal/Debug Settings";
        internal const string DebugPanelPath = "KDebugger/Internal/Panel/DebugPanel";

        internal const string InfoBarLabelColor = "#9A9A9A";

        public static readonly NumberFormatInfo NumberFormat = new NumberFormatInfo
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = " ",
        };

        #endregion
    }
}