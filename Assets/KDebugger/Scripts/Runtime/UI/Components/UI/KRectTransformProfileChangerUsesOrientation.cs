using KDebugger.Utility;
using UnityEngine;

namespace KDebugger.UI.Components.UI
{
    [ExecuteInEditMode]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(KRectTransformProfiles))]
    [AddComponentMenu("KDebugger/UI/K RectTransform Profile Changer Uses Orientation")]
    public sealed class KRectTransformProfileChangerUsesOrientation : MonoBehaviour
    {
        [SerializeField] private bool _invert;

        public bool Invert
        {
            get => _invert;
            set
            {
                _invert = value;
                
                SetProfile();
            }
        }

        private KRectTransformProfiles _rectTransformProfiles;
        private KRectTransformProfiles RectTransformProfiles => _rectTransformProfiles
            ? _rectTransformProfiles
            : _rectTransformProfiles = GetComponent<KRectTransformProfiles>();

        private void SetProfile()
        {
            if (_invert)
            {
                RectTransformProfiles.UseProfile(KScreenUtility.IsLandscape()
                    ? (byte) 1
                    : (byte) 0);
            }
            else
            {
                RectTransformProfiles.UseProfile(KScreenUtility.IsLandscape()
                    ? (byte) 0
                    : (byte) 1);
            }
        }

#if UNITY_EDITOR
        private void Update()
        {
            SetProfile();
        }
#endif
    }
}