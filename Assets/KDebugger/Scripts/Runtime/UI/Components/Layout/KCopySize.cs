using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.UI.Components.Layout
{
    [ExecuteAlways]
    [AddComponentMenu("KDebugger/Layout/K Copy Size")]
    public sealed class KCopySize : MonoBehaviour
    {
        [SerializeField] private CopySizeMode _copyMode;
        [SerializeField] private CopySizeTarget _copyTarget;
        [SerializeField] private RectTransform _target;
        [Space]
        [SerializeField] private bool _width;
        [SerializeField] private bool _height;

        private RectTransform _from;
        private RectTransform _to;
        private LayoutElement _layoutElement;

        private RectTransform _rectTransform;
        private RectTransform RectTransform => _rectTransform = _rectTransform
            ? _rectTransform 
            : (RectTransform)transform;

        private void Awake()
        {
            if (!Application.isPlaying) return;
            
            _layoutElement = RectTransform.GetComponent<LayoutElement>();
            
            Setup();
        }

        private void Update()
        {
            if (!_from || !_to) return;

            var fromSizeDelta = _from.sizeDelta;

            if (_width)
            {
                if (_layoutElement)
                {
                    _layoutElement.minWidth = fromSizeDelta.x;
                    _layoutElement.preferredWidth = fromSizeDelta.x;
                }
                else
                {
                    _to.sizeDelta = new Vector2(fromSizeDelta.x, _to.sizeDelta.y);
                }
            }

            if (_height)
            {
                if (_layoutElement)
                {
                    _layoutElement.minHeight = fromSizeDelta.y;
                    _layoutElement.preferredHeight = fromSizeDelta.y;
                }
                else
                {
                    _to.sizeDelta = new Vector2(_to.sizeDelta.x, fromSizeDelta.y);
                }
            }
        }
        
        private void OnTransformParentChanged()
        {
            if (_copyTarget != CopySizeTarget.Parent) return;
            
            Reset();
            Setup();
        }
        
        private void OnTransformChildrenChanged()
        {
            if (_copyTarget != CopySizeTarget.Children) return;
            
            Reset();
            Setup();
        }
        
        private void Setup()
        {
            switch (_copyTarget)
            {
                case CopySizeTarget.Children:
                    _target = (RectTransform) transform.GetChild(0);
                    break;
                case CopySizeTarget.Parent:
                    _target = (RectTransform) transform.parent;
                    break;
                case CopySizeTarget.Target:
                    break;
            }
            
            switch (_copyMode)
            {
                case CopySizeMode.CopyForTarget:
                    _from = RectTransform;
                    _to = _target;
                    break;
                case CopySizeMode.CopyFromTarget:
                    _from = _target;
                    _to = RectTransform;
                    break;
            }
        }
        
        private void Reset()
        {
            _layoutElement = null;
            _target = null;
            _from = null;
            _to = null;
        }
        
#if UNITY_EDITOR
        private void OnValidate()
        {
            Setup();
            
            if (_layoutElement) return;
            
            _layoutElement = GetComponent<LayoutElement>();
        }
#endif
        
        public enum CopySizeMode
        {
            CopyFromTarget,
            CopyForTarget,
        }
        
        public enum CopySizeTarget
        {
            Parent,
            Children,
            Target,
        }
    }
}