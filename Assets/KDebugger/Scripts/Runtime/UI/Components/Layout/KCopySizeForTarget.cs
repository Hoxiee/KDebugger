using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.UI.Components.Layout
{
    [ExecuteAlways]
    [AddComponentMenu("KDebugger/Layout/K Copy Size For Target")]
    public sealed class KCopySizeForTarget : MonoBehaviour
    {
        [SerializeField] private RectTransform _target;
        [SerializeField] private bool _width;
        [SerializeField] private bool _height;

        private LayoutElement _layoutElement;

        private RectTransform _rectTransform;
        private RectTransform RectTransform => _rectTransform = _rectTransform
            ? _rectTransform 
            : transform as RectTransform;

        private void Awake()
        {
            if (!Application.isPlaying) return;
            
            _layoutElement = _target.GetComponent<LayoutElement>();
        }

        private void Update()
        {
            if (!_target) return;

            var rectTransformSizeDelta = RectTransform.sizeDelta;

            if (_width)
            {
                if (_layoutElement)
                {
                    _layoutElement.minWidth = rectTransformSizeDelta.x;
                    _layoutElement.preferredWidth = rectTransformSizeDelta.x;
                }
                else
                {
                    _target.sizeDelta = new Vector2(rectTransformSizeDelta.x, _target.sizeDelta.y);
                }
            }

            if (_height)
            {
                if (_layoutElement)
                {
                    _layoutElement.minHeight = rectTransformSizeDelta.y;
                    _layoutElement.preferredHeight = rectTransformSizeDelta.y;
                }
                else
                {
                    _target.sizeDelta = new Vector2(_target.sizeDelta.x, rectTransformSizeDelta.y);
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
            if (!_target || _layoutElement) return;
            
            _layoutElement = _target.GetComponent<LayoutElement>();
        }
#endif
    }
}