using UnityEngine;

namespace KDebugger.UI.Components.Layout
{
    public sealed class KAnchorAdjuster : MonoBehaviour
    {
        [SerializeField] private RectTransform _firstTarget;
        [SerializeField] private RectTransform _secondTarget;
        [Space]
        [SerializeField, Range(0, 1)] private float _splitValue;
        
        [Header("Config")]
        [SerializeField] private bool _useScreenOrientation;
        [SerializeField] private bool _invert;
    }
}