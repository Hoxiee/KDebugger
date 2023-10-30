using System.Reflection;
using UnityEditor.IMGUI.Controls;

namespace KDebugger.Plugins.TriInspector.UnityInternalBridge
{
    internal class AdvancedDropdownProxy
    {
        public static void SetShowHeader(AdvancedDropdown dropdown, bool showHeader)
        {
            var dropdownInstance = typeof(AdvancedDropdown)
                .GetField("m_WindowInstance", BindingFlags.NonPublic | BindingFlags.Instance)!
                .GetValue(dropdown);
            
            dropdownInstance.GetType()
                .GetProperty("showHeader", BindingFlags.NonPublic | BindingFlags.Instance)!
                .SetValue(dropdownInstance, showHeader);
        }
    }
}