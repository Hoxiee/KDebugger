using KDebugger.Utility;
using UnityEngine;

namespace KDebugger.UI.Components.UI
{
    [ExecuteInEditMode]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(KRectTransformProfiles))]
    [AddComponentMenu("KDebugger/UI/K RectTransform Profile Changer (orientation based)")]
    public sealed class KRectTransformProfileChangerOrientationBased : MonoBehaviour
    {
        [SerializeField] private bool _invert;

        public bool Invert
        {
            get => _invert;
            set
            {
                _invert = value;
                
                UpdateProfile();
            }
        }

        private KRectTransformProfiles _rectTransformProfiles;
        private KRectTransformProfiles RectTransformProfiles => _rectTransformProfiles
            ? _rectTransformProfiles
            : _rectTransformProfiles = GetComponent<KRectTransformProfiles>();

        private void OnRectTransformDimensionsChange()
        {
            UpdateProfile();
        }

        public void UpdateProfile()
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
    }
}