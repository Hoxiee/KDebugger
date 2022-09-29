using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Kato.KDebugger.Runtime.UI.Components
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [AddComponentMenu("KDebugger/UI/K Above Rect Content Size Fitter")]
    public class KAboveRectContentSizeFitter : UIBehaviour, ILayoutSelfController
    {
        [SerializeField] private FitMode _horizontalFit = FitMode.Unconstrained;
        [SerializeField] private FitMode _verticalFit = FitMode.Unconstrained;

        private DrivenRectTransformTracker _tracker;

        public FitMode HorizontalFit
        { 
            get => _horizontalFit;
            set
            {
                _horizontalFit = value;
                
                SetDirty();
            }
        }

        public FitMode VerticalFit
        { 
            get => _verticalFit;
            set
            {
                _verticalFit = value;
                
                SetDirty();
            }
        }

        private Vector2? _rectSize;
        
        private RectTransform _rectTransform;
        private RectTransform RectTransform => _rectTransform = _rectTransform 
            ? _rectTransform 
            : transform as RectTransform;

        protected override void OnEnable()
        {
            base.OnEnable();
            
            SetDirty();
        }

        protected override void OnDisable()
        {
            _tracker.Clear();
            
            LayoutRebuilder.MarkLayoutForRebuild(RectTransform);
            
            base.OnDisable();
        }
        
        protected override void OnRectTransformDimensionsChange()
        {
            SetDirty();
        }

        public virtual void SetLayoutHorizontal()
        {
            _tracker.Clear();
            
            HandleSelfFittingAlongAxis(0);
        }

        public virtual void SetLayoutVertical()
        {
            _tracker.Clear();
            
            HandleSelfFittingAlongAxis(1);
        }

        private void HandleSelfFittingAlongAxis(int axis)
        {
            var fitting = axis == 0 ? HorizontalFit : VerticalFit;

            if (fitting != FitMode.PreferredSize)
            {
                _tracker.Add(this, _rectTransform, DrivenTransformProperties.None);
                
                return;
            }
            
            _tracker.Add(this, RectTransform, axis == 0 
                ? DrivenTransformProperties.SizeDeltaX 
                : DrivenTransformProperties.SizeDeltaY);
            
            _rectSize = _rectSize ?? _rectTransform.rect.size;
            
            var rectSize = axis == 0 ? _rectSize.Value.x : _rectSize.Value.y;
            var preferredSize = LayoutUtility.GetPreferredSize(RectTransform, axis);

            if (preferredSize >= rectSize)
            {
                RectTransform.SetSizeWithCurrentAnchors((RectTransform.Axis) axis, preferredSize);
            }
            else
            {
                RectTransform.sizeDelta = axis == 0 
                    ? new Vector2(0, RectTransform.sizeDelta.y) 
                    : new Vector2(RectTransform.sizeDelta.x, 0) ;
            }
        }

        private void SetDirty()
        {
            if (!IsActive())
                return;

            LayoutRebuilder.MarkLayoutForRebuild(RectTransform);
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            _rectTransform = transform as RectTransform;
            
            SetDirty();
        }
#endif
        
        public enum FitMode
        {
            Unconstrained,
            PreferredSize,
        }
    }
}