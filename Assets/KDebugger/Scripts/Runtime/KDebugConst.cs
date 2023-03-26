using System.Globalization;

namespace KDebugger
{
    public static class KDebugConst
    {
        #region General

        internal const string TAB_PREFIX = "kdebugger.";
        internal const string CONTROL_BAR_TAB_PREFIX = "kdebugger.control_bar.";

        internal const string INTERNAL_SETTINGS_PATH = "KDebugger/Internal/Debug Settings";
        internal const string DEBUG_PANEL_PATH = "KDebugger/Internal/Panel/DebugPanel";

        internal const string INFO_BAR_LABEL_COLOR = "#9A9A9A";

        public static readonly NumberFormatInfo NumberFormat = new NumberFormatInfo
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = " ",
        };

        #endregion
    }
}