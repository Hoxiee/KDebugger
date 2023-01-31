using System;
using KDebugger.Utility;
using UnityEngine;

namespace KDebugger.UI.Components.UI
{
    [ExecuteInEditMode]
    [DisallowMultipleComponent]
    [AddComponentMenu("KDebugger/UI/K RectTransform Profile Changer")]
    public sealed class KRectTransformProfileChanger : MonoBehaviour
    {
        [Header("Config - Screen Orientation")]
        [SerializeField] private bool _useScreenOrientation;
        [SerializeField] private bool _invert;

        [Header("Config - Profiles")]
        [SerializeField] private int _defaultProfileId;
        [SerializeField] private int _currentProfileId;
        [Space]
        [SerializeField] private RectTransformProfile[] _profiles = Array.Empty<RectTransformProfile>();

        public bool UseScreenOrientation
        {
            get => _useScreenOrientation;
            set
            {
                _useScreenOrientation = value;

                if (!value)
                {
                    UseDefaultProfile();
                }
                else
                {
                    Refresh();
                }
            }
        }

        public bool Invert
        {
            get => _invert;
            set
            {
                _invert = value;
                
                Refresh();
            }
        }

        private void Start()
        {
            KScreenUtility.OrientationChanged += Refresh;
        }

        private void OnDestroy()
        {
            KScreenUtility.OrientationChanged -= Refresh;
        }

        private void OnEnable()
        {
            Refresh();
        }
        
        public void UseProfile(int profileId)
        {
            if (profileId >= _profiles.Length) return;
            if (profileId == _currentProfileId) return;

            UpdateProfile(profileId);

            _currentProfileId = profileId;
        }

        public void UseDefaultProfile()
        {
            UseProfile(_defaultProfileId);
        }

        private void Refresh(KScreenUtility.Orientation orientation)
        {
            Refresh();
        }

        private void Refresh()
        {
            if (!UseScreenOrientation) return;
            
            if (Invert)
            {
                UseProfile(KScreenUtility.IsLandscape ? 1 : 0);
            }
            else
            {
                UseProfile(KScreenUtility.IsLandscape ? 0 : 1);
            }
        }

        private void UpdateProfile(int id)
        {
            if (id >= _profiles.Length) return;
            
            foreach (var entry in _profiles[id].Entries)
            {
                foreach (var target in entry.Targets)
                {
                    if (!target) continue;

                    if (entry.AnchorMin != NegativeVector2)
                    {
                        target.anchorMin.Set(entry.AnchorMin.x, entry.AnchorMin.y);
                    }

                    if (entry.AnchorMax != NegativeVector2)
                    {
                        target.anchorMax.Set(entry.AnchorMax.x, entry.AnchorMax.y);
                    }

                    if (entry.AnchoredPosition != NegativeVector2)
                    {
                        target.anchoredPosition.Set(entry.AnchoredPosition.x, entry.AnchoredPosition.y);
                    }

                    if (entry.SizeDelta != NegativeVector2)
                    {
                        target.sizeDelta.Set(entry.SizeDelta.x, entry.SizeDelta.y);
                    }
                }
            }
        }

#if UNITY_EDITOR
        private void Update()
        {
            Editor_Update();
        }
        
        private void OnValidate()
        {
            if (_currentProfileId >= _profiles.Length)
            {
                _currentProfileId = _profiles.Length - 1;
            }
            
            Editor_Update();
        }
        
        private void Editor_Update()
        {
            if (Application.isPlaying) return;
        
            if (UseScreenOrientation)
            {
                Refresh();
            }
            else
            {
                UpdateProfile(_currentProfileId);
            }
        }
#endif

        [Serializable]
        public sealed class RectTransformProfile
        {
            [SerializeField] private string _name;
            [SerializeField] private ProfileEntry[] _entries = Array.Empty<ProfileEntry>();

            public string Name => _name;
            public ProfileEntry[] Entries => _entries;

            [Serializable]
            public sealed class ProfileEntry
            {
                [SerializeField] private RectTransform[] _targets = Array.Empty<RectTransform>();
                [Space]
                [SerializeField] private Vector2 _anchorMin = NegativeVector2;
                [SerializeField] private Vector2 _anchorMax = NegativeVector2;
                [SerializeField] private Vector2 _anchoredPosition = NegativeVector2;
                [SerializeField] private Vector2 _sizeDelta = NegativeVector2;

                public RectTransform[] Targets => _targets;
                
                public Vector2 AnchorMin => _anchorMin;
                public Vector2 AnchorMax => _anchorMax;
                public Vector2 AnchoredPosition => _anchoredPosition;
                public Vector2 SizeDelta => _sizeDelta;
            }
        }

        private static Vector2 NegativeVector2 => Vector2.one * -1;
    }
}
