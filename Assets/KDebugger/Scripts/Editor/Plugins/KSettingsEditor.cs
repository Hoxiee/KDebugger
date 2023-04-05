using KDebugger.Core.Services.Settings;
using KDebugger.Plugins.MarkupAttributes.Editor;
using UnityEditor;

namespace KDebugger.Editor.Plugins
{
    [CustomEditor(typeof(KSettings), true)]
    public sealed class KSettingsEditor : MarkedUpEditor
    {
        
    }
}