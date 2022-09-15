using UnityEngine;

namespace Kato.KDebugger.Runtime.UI.Components
{
    [ExecuteInEditMode]
    [RequireComponent(typeof(RectTransform))]
    public abstract class KResponsive : MonoBehaviour
    {
        protected RectTransform RectTransform => (RectTransform) transform;

        private bool _refresh = false;

        private void OnEnable() => _refresh = true;
        private void OnRectTransformDimensionsChange() => _refresh = true;

        private void Update()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                Refresh();
                
                return;
            }
#endif

            if (!_refresh) return;
            
            Refresh();

            _refresh = false;
        }

        protected abstract void Refresh();
    }
}