using UnityEngine;

namespace KDebugger.UI.Settings
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-19999)]
    [RequireComponent(typeof(Canvas))]
    [AddComponentMenu("KDebugger/Settings/K Canvas Sort Order Settings Setup")]
    public sealed class CanvasSortOrderSettingsSetup : MonoBehaviour
    {
        [SerializeField] private int _increment;
        
        private Canvas _canvas;
        
        private void Awake()
        {
            _canvas = _canvas ? _canvas : GetComponent<Canvas>();
            
            _canvas.sortingOrder = KDebug.Settings.UI.SortingOrder + _increment;
        }
        
#if UNITY_EDITOR
        private void OnValidate()
        {
            Editor_Setup();
        }

        private void Editor_Setup()
        {
            if (!KDebug.InternalSettings.CurrentSettings) return;
            
            _canvas = _canvas ? _canvas : GetComponent<Canvas>();
            
            _canvas.sortingOrder = KDebug.InternalSettings.CurrentSettings.UI.SortingOrder + _increment;
        }
#endif
    }
}