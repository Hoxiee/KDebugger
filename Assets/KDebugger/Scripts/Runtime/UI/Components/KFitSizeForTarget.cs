using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger.Runtime.UI.Components
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [AddComponentMenu("KDebugger/UI/K Fit Size For Target")]
    public sealed class KFitSizeForTarget : MonoBehaviour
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
            if (!_target || !RectTransform) return;

            if (_width)
            {
                if (_layoutElement)
                {
                    _layoutElement.minWidth = RectTransform.sizeDelta.x;
                    _layoutElement.preferredWidth = RectTransform.sizeDelta.x;
                }
                else
                {
                    _target.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, RectTransform.sizeDelta.x);
                }
            }

            if (_height)
            {
                if (_layoutElement)
                {
                    _layoutElement.minHeight = RectTransform.sizeDelta.y;
                    _layoutElement.preferredHeight = RectTransform.sizeDelta.y;
                }
                else
                {
                    _target.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, RectTransform.sizeDelta.y);
                }
                
            }
        }

        private void Reset()
        {
            _layoutElement = null;
            _rectTransform = null;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!_target) return;
            
            _layoutElement = _target.GetComponent<LayoutElement>();
            _rectTransform = transform as RectTransform;
        }
#endif
    }
}