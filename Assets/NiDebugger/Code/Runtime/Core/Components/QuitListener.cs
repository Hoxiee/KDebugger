using UnityEditor;
using UnityEngine;

namespace NiDebugger.Core
{
#if !NI_DEBUGGER_DEV
    [AddComponentMenu("")]
#endif
    [DisallowMultipleComponent]
    internal sealed class QuitListener : MonoBehaviour
    {
#if UNITY_EDITOR
        private void OnApplicationQuit()
        {
            var key = Constants.DEBUGGER_NAME + $"{NiBootSettings.ProjectID}_RestartRequest";
            
            if (EditorPrefs.HasKey(key))
            {
                EditorPrefs.DeleteKey(key);
                EditorApplication.EnterPlaymode();
            }
        }
#endif
    }
}