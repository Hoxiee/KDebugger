using KDebugger.Utility;
using UnityEngine;

namespace KDebugger.UI.Components
{
    [ExecuteInEditMode]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(KRectTransformProfile))]
    public sealed class KRectTransformProfileUseOrientation : MonoBehaviour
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

        private KRectTransformProfile _rectTransformProfile;
        private KRectTransformProfile RectTransformProfile => _rectTransformProfile
            ? _rectTransformProfile
            : _rectTransformProfile = GetComponent<KRectTransformProfile>();

        private void SetProfile()
        {
            if (_invert)
            {
                RectTransformProfile.UseProfile(KScreenUtility.IsLandscape()
                    ? (byte) 1
                    : (byte) 0);
            }
            else
            {
                RectTransformProfile.UseProfile(KScreenUtility.IsLandscape()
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