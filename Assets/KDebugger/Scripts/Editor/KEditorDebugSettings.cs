using System.IO;
using UnityEditor;
using UnityEngine;

namespace KDebugger.Editor
{
    [CreateAssetMenu(menuName = "KDebugger/Internal/Editor Debug Settings")]
    public sealed class KEditorDebugSettings : ScriptableObject
    {
        private static KEditorDebugSettings _instance;

        public static KEditorDebugSettings Instance => _instance
            ? _instance
            : _instance = AssetDatabase.LoadAssetAtPath<KEditorDebugSettings>(
                Path.Combine(KDebugEditor.RootPath, "Settings", "Editor", "Editor Debug Settings.asset"));

        [SerializeField] private string[] _directoriesToDisable;

        public string[] DirectoriesToDisable => _directoriesToDisable;
    }
}