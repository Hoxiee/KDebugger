using UnityEngine;

namespace KDebugger
{
    [CreateAssetMenu(menuName = "KDebugger/Internal/Internal Debug Settings")]
    public sealed class KInternalSettings : ScriptableObject
    {
        [Header("Config")]
        [SerializeField] private bool _autoInitialize = true;

        [Header("General")]
        [SerializeField] private KSettings _currentSettings;

        public bool AutoInitialize => _autoInitialize;
        
        public KSettings CurrentSettings => _currentSettings;
    }
}