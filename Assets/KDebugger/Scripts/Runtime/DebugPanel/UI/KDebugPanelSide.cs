using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger.Runtime.DebugPanel.UI
{
    [ExecuteInEditMode]
    [DisallowMultipleComponent]
    public sealed class KDebugPanelSide : MonoBehaviour
    {
        [Header("Orientation config")]
        [SerializeField] private float landscapeWidth = 300;
        [SerializeField] private float portraitWidth = 100;

        private RectTransform RectTransform => (RectTransform) transform;
        private static bool IsLandscape => Screen.width > Screen.height;

        private void OnEnable()
        {
            if (!Application.isPlaying) return;
        
            InvokeRepeating(nameof(FixPanelWidthWithOrientation), 0, 1f);
        }

        private void OnDisable()
        {
            if (!Application.isPlaying) return;

            CancelInvoke(nameof(FixPanelWidthWithOrientation));
        }

#if UNITY_EDITOR
        private void Update()
        {
            if (Application.isPlaying) return;
            
            FixPanelWidthWithOrientation();
        }
#endif

        private void FixPanelWidthWithOrientation()
        {
            var size = IsLandscape ? landscapeWidth : portraitWidth;
            
            RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);

            if (TryGetComponent<LayoutElement>(out var layoutElement))
            {
                layoutElement.preferredWidth = size;
            }
        }
    }
}