using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.UI.Components.Layout
{
    [ExecuteAlways]
    [AddComponentMenu("KDebugger/Layout/K Size Equalizer")]
    public sealed class KSizeEqualizer : MonoBehaviour
    {
        [SerializeField] private FitType _fitType;

        private LayoutElement _layoutElement;

        private RectTransform _rectTransform;

        private RectTransform RectTransform => _rectTransform = _rectTransform
            ? _rectTransform
            : transform as RectTransform;

        private void Awake()
        {
            if (!Application.isPlaying) return;

            _layoutElement = GetComponent<LayoutElement>();
        }

        private void Update()
        {
            var rectTransformSizeDelta = RectTransform.sizeDelta;

            switch (_fitType)
            {
                case FitType.WidthFromHeight:
                {
                    if (_layoutElement)
                    {
                        _layoutElement.minWidth = rectTransformSizeDelta.y;
                        _layoutElement.preferredWidth = rectTransformSizeDelta.y;
                    }
                    else
                    {
                        RectTransform.sizeDelta = new Vector2(rectTransformSizeDelta.y, rectTransformSizeDelta.y);
                    }
                    
                    break;
                }
                case FitType.HeightFromWidth:
                {
                    if (_layoutElement)
                    {
                        _layoutElement.minHeight = rectTransformSizeDelta.x;
                        _layoutElement.preferredHeight = rectTransformSizeDelta.x;
                    }
                    else
                    {
                        RectTransform.sizeDelta = new Vector2(RectTransform.sizeDelta.x, rectTransformSizeDelta.x);
                    }
                    
                    break;
                }
            }
        }

        private void Reset()
        {
            _layoutElement = null;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_layoutElement) return;

            _layoutElement = GetComponent<LayoutElement>();
        }
#endif
        
        private enum FitType
        {
            WidthFromHeight,
            HeightFromWidth,
        }
    }
}