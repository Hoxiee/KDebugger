using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.UI.Components.Layout
{
    [ExecuteAlways]
    [AddComponentMenu("KDebugger/Layout/K Copy Size From Target")]
    public sealed class KCopySizeFromTarget : MonoBehaviour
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
            
            _layoutElement = RectTransform.GetComponent<LayoutElement>();
        }

        private void Update()
        {
            if (!_target) return;
            
            var targetSizeDelta = _target.sizeDelta;

            if (_width)
            {
                if (_layoutElement)
                {
                    _layoutElement.minWidth = targetSizeDelta.x;
                    _layoutElement.preferredWidth = targetSizeDelta.x;
                }
                else
                {
                    RectTransform.sizeDelta = new Vector2(targetSizeDelta.x, RectTransform.sizeDelta.y);
                }
            }

            if (_height)
            {
                if (_layoutElement)
                {
                    _layoutElement.minHeight = targetSizeDelta.y;
                    _layoutElement.preferredHeight = targetSizeDelta.y;
                }
                else
                {
                    RectTransform.sizeDelta = new Vector2(RectTransform.sizeDelta.x, targetSizeDelta.y);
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
    }
}