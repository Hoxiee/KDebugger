using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger.Runtime.UI.Components
{
    [ExecuteInEditMode]
    public sealed class KFitSizeForTarget : MonoBehaviour
    {
        [SerializeField] private RectTransform _target;
        [SerializeField] private bool _width;
        [SerializeField] private bool _height;

        private LayoutElement _layoutElement;
        private RectTransform _rectTransform;

        private void Awake()
        {
            if (!Application.isPlaying) return;
            
            _layoutElement = _target.GetComponent<LayoutElement>();
            _rectTransform = transform as RectTransform;
        }

        private void Update()
        {
            #if UNITY_EDITOR
            {
                if (_target)
                {
                    _layoutElement ??= _target.GetComponent<LayoutElement>();
                }
                
                _rectTransform ??= transform as RectTransform;
            }
            #endif
            
            if (!_target) return;

            if (_width)
            {
                if (_layoutElement)
                {
                    _layoutElement.minWidth = _rectTransform!.sizeDelta.x;
                    _layoutElement.preferredWidth = _rectTransform.sizeDelta.x;
                }
                else
                {
                    _target.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _rectTransform!.sizeDelta.x);
                }
            }

            if (_height)
            {
                if (_layoutElement)
                {
                    _layoutElement.minHeight = _rectTransform!.sizeDelta.y;
                    _layoutElement.preferredHeight = _rectTransform.sizeDelta.y;
                }
                else
                {
                    _target.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, _rectTransform!.sizeDelta.y);
                }
                
            }
        }
    }
}