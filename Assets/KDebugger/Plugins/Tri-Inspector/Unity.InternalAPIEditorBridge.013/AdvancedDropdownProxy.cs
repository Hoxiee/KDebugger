using System.Reflection;
using UnityEditor.IMGUI.Controls;

namespace KDebugger.Plugins.TriInspector.UnityInternalBridge
{
    internal class AdvancedDropdownProxy
    {
        public static void SetShowHeader(AdvancedDropdown dropdown, bool showHeader)
        {
            dropdown.m_WindowInstance.showHeader = showHeader;
            
            // var dropdownInstance = typeof(AdvancedDropdown)
            //     .GetField("m_WindowInstance", BindingFlags.NonPublic)!
            //     .GetValue(dropdown);
            //
            // dropdownInstance.GetType()
            //     .GetProperty("showHeader")!
            //     .SetValue(dropdownInstance, showHeader);
        }
    }
}