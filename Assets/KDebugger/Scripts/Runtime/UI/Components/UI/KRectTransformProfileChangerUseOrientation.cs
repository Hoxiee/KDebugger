using KDebugger.Utility;
using UnityEngine;

namespace KDebugger.UI.Components.UI
{
    [ExecuteInEditMode]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(KRectTransformProfileChanger))]
    [AddComponentMenu("KDebugger/UI/K RectTransform Profile Changer (Use orientation)")]
    public sealed class KRectTransformProfileChangerUseOrientation : MonoBehaviour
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

        private KRectTransformProfileChanger _rectTransformProfileChanger;
        private KRectTransformProfileChanger RectTransformProfileChanger => _rectTransformProfileChanger
            ? _rectTransformProfileChanger
            : _rectTransformProfileChanger = GetComponent<KRectTransformProfileChanger>();

        private void OnRectTransformDimensionsChange()
        {
            UpdateProfile();
        }

        public void UpdateProfile()
        {
            if (_invert)
            {
                RectTransformProfileChanger.UseProfile(KScreenUtility.IsLandscape()
                    ? (byte) 1
                    : (byte) 0);
            }
            else
            {
                RectTransformProfileChanger.UseProfile(KScreenUtility.IsLandscape()
                    ? (byte) 0
                    : (byte) 1);
            }
        }
    }
}