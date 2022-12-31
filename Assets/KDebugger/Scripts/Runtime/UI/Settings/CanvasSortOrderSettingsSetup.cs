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

        private void Awake()
        {
            var canvas = GetComponent<Canvas>();

            canvas.sortingOrder = KDebug.Settings.UI.SortingOrder + _increment;
        }
    }
}