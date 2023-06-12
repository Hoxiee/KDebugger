using UnityEditor.IMGUI.Controls;

namespace KDebugger.Plugins.TriInspector.UnityInternalAPIEditorBridge012
{
    internal class AdvancedDropdownProxy
    {
        public static void SetShowHeader(AdvancedDropdown dropdown, bool showHeader)
        {
            dropdown.m_WindowInstance.showHeader = showHeader;
        }
    }
}