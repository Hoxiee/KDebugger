using UnityEngine;

namespace KDebugger.Editor
{
    [CreateAssetMenu(menuName = "KDebugger/Internal/Editor Debug Settings")]
    public sealed class KEditorDebugSettings : ScriptableObject
    {
        [SerializeField] private string[] _directoriesToDisable;

        public string[] DirectoriesToDisable => _directoriesToDisable;
    }
}