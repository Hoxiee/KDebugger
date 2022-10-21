using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.UI.Components.Layout
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [AddComponentMenu("KDebugger/Layout/K Fit Size From Target")]
    public sealed class KFitSizeFromTarget : MonoBehaviour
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
            
            _layoutElement = GetComponent<LayoutElement>();
        }

        private void Update()
        {
            if (!_target) return;

            if (_width)
            {
                if (_layoutElement)
                {
                    _layoutElement.minWidth = _target.sizeDelta.x;
                    _layoutElement.preferredWidth = _target.sizeDelta.x;
                }
                else
                {
                    RectTransform.sizeDelta = new Vector2(_target.sizeDelta.x, RectTransform.sizeDelta.y);
                }
            }

            if (_height)
            {
                if (_layoutElement)
                {
                    _layoutElement.minHeight = _target.sizeDelta.y;
                    _layoutElement.preferredHeight = _target.sizeDelta.y;
                }
                else
                {
                    RectTransform.sizeDelta = new Vector2(RectTransform.sizeDelta.x, _target.sizeDelta.y);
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