using System;
using KDebugger.Utility;
using UnityEngine;

namespace KDebugger.UI.Components.Responsive
{
    [ExecuteInEditMode]
    [RequireComponent(typeof(RectTransform))]
    public abstract class KResponsive : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private RefreshMode _refreshMode;
        
        private bool _dirty;
        
        private RectTransform _rectTransform;
        protected RectTransform RectTransform => _rectTransform
            ? _rectTransform
            : _rectTransform = (RectTransform)transform;
        
        private void OnEnable()
        {
            _dirty = true;

            KScreenUtility.OrientationChanged += Refresh_UseScreenOrientation;
        }
        
        private void OnDisable()
        {
            KScreenUtility.OrientationChanged -= Refresh_UseScreenOrientation;
        }
        
        private void OnRectTransformDimensionsChange()
        {
            if (_refreshMode == RefreshMode.Default)
            {
                _dirty = true;
            }
        }
        
        private void Update()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                RefreshUseRefreshMode(_refreshMode);
                
                return;
            }
#endif
            
            if (!_dirty) return;
            
            RefreshUseRefreshMode(_refreshMode);
            
            _dirty = false;
        }
        
        public void SetRefreshMode(RefreshMode mode)
        {
            _refreshMode = _refreshMode == mode
                ? _refreshMode
                : mode;
            
            RefreshUseRefreshMode(_refreshMode);
        }
        
        public void SetDirty()
        {
            _dirty = true;
        }
        
        private void RefreshUseRefreshMode(RefreshMode refreshMode)
        {
            switch (refreshMode)
            {
                case RefreshMode.Default:
                    Refresh_Default();
                    break;
                case RefreshMode.UseScreenOrientation:
                    Refresh_UseScreenOrientation(KScreenUtility.CurrentOrientation);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(refreshMode), refreshMode, null);
            }
        }
        
        protected abstract void Refresh_Default();
        protected abstract void Refresh_UseScreenOrientation(KScreenUtility.ScreenOrientation orientation);
        
        public enum RefreshMode
        {
            Default,
            UseScreenOrientation,
        }
    }
}