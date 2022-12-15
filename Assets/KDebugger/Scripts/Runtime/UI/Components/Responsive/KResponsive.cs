using UnityEngine;

namespace KDebugger.UI.Components.Responsive
{
    [ExecuteInEditMode]
    [RequireComponent(typeof(RectTransform))]
    public abstract class KResponsive : MonoBehaviour
    {
        protected RectTransform RectTransform => (RectTransform) transform;

        private bool _dirty;

        private void OnEnable() => _dirty = true;
        private void OnRectTransformDimensionsChange() => _dirty = true;

        private void Update()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                Refresh();
                
                return;
            }
#endif

            if (!_dirty) return;
            
            Refresh();

            _dirty = false;
        }

        protected abstract void Refresh();
    }
}