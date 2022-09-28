using Kato.KDebugger.Runtime.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger.Runtime.UI.Settings
{
    [DisallowMultipleComponent]
    [AddComponentMenu("KDebugger/Settings/K Scroll Settings Setup")]
    public sealed class ScrollSettingsSetup : MonoBehaviour
    {
        [Header("Standalone Config")]
        [SerializeField] private ScrollRect.MovementType _movementTypeStandalone = ScrollRect.MovementType.Clamped;
        [SerializeField] private bool inertiaStandalone = false;

        [Header("Mobile Config")]
        [SerializeField] private ScrollRect.MovementType _movementTypeMobile = ScrollRect.MovementType.Elastic; 
        [SerializeField] private bool inertiaMobile = true;

        private void Awake()
        {
            var scrollRect = GetComponent<ScrollRect>();

            scrollRect.scrollSensitivity = KSettings.Instance.UI.ScrollSensitivity;

            if (KDebuggerUtility.IsMobilePlatform())
            {
                scrollRect.movementType = _movementTypeMobile;
                scrollRect.inertia = inertiaMobile;
            }
            else
            {
                scrollRect.movementType = _movementTypeStandalone;
                scrollRect.inertia = inertiaStandalone;
            }
        }
    }
}