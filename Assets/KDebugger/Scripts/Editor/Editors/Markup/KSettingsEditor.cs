using KDebugger.Plugins.MarkupAttributes.Editor;
using KDebugger.Services.Settings;
using UnityEditor;

namespace KDebugger.Editor.Editors.Markup
{
    [CustomEditor(typeof(KSettings), true)]
    public sealed class KSettingsEditor : MarkedUpEditor
    {
        
    }
}