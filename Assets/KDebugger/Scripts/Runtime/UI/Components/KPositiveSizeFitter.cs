using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Kato.KDebugger.Runtime.UI.Components
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [AddComponentMenu("KDebugger/K Positive Content Size Fitter", 51)]
    public class KPositiveSizeFitter : UIBehaviour, ILayoutSelfController
    {
        [SerializeField] private FitMode _horizontalFit = FitMode.Unconstrained;
        [SerializeField] private FitMode _verticalFit = FitMode.Unconstrained;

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

        private RectTransform _rectTransform;
        private Vector2? _rectSize;

        private RectTransform RectTransform => _rectTransform ??= transform as RectTransform;

        protected override void OnEnable()
        {
            base.OnEnable();
            
            SetDirty();
        }

        protected override void OnDisable()
        {
            LayoutRebuilder.MarkLayoutForRebuild(RectTransform);
            
            base.OnDisable();
        }
        
        protected override void OnRectTransformDimensionsChange()
        {
            SetDirty();
        }

        public virtual void SetLayoutHorizontal()
        {
            if (HorizontalFit != FitMode.PreferredSize) return;

            _rectSize ??= _rectTransform.rect.size;

            var preferredSize = LayoutUtility.GetPreferredSize(RectTransform, 0);

            if (preferredSize >= _rectSize.Value.x)
            {
                RectTransform.SetSizeWithCurrentAnchors((RectTransform.Axis) 0, preferredSize);
            }
            else
            {
                RectTransform.sizeDelta = new Vector2(0, RectTransform.sizeDelta.y);
            }
        }

        public virtual void SetLayoutVertical()
        {
            if (VerticalFit != FitMode.PreferredSize) return;
            
            _rectSize ??= _rectTransform.rect.size;
            
            var preferredSize = LayoutUtility.GetPreferredSize(RectTransform, 1);
            
            if (preferredSize >= _rectSize.Value.y)
            {
                RectTransform.SetSizeWithCurrentAnchors((RectTransform.Axis) 1, preferredSize);
            }
            else
            {
                RectTransform.sizeDelta = new Vector2(RectTransform.sizeDelta.x, 0);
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