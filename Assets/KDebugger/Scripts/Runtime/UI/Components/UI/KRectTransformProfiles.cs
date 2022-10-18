using System;
using System.Collections.Generic;
using UnityEngine;

namespace KDebugger.UI.Components.UI
{
    [ExecuteInEditMode]
    [DisallowMultipleComponent]
    [AddComponentMenu("KDebugger/UI/K RectTransform Profiles")]
    public sealed class KRectTransformProfiles : MonoBehaviour
    {
        #if UNITY_EDITOR
        [NaughtyAttributes.Dropdown("GetProfileIds")]
        #endif
        [SerializeField] private byte _currentProfileId;
        [Space]
        #if UNITY_2019
        [NaughtyAttributes.ReorderableList]
        #endif
        [SerializeField] private RectTransformProfile[] _profiles = new RectTransformProfile[0];

        public void UseProfile(byte profileId)
        {
            if (profileId >= _profiles.Length) return;
            if (profileId == _currentProfileId) return;

            UpdateProfile(_profiles[profileId]);

            _currentProfileId = profileId;
        }

        private void UpdateProfile(RectTransformProfile profile)
        {
            foreach (var entry in profile.Entries)
            {
                foreach (var target in entry.Targets)
                {
                    if (!target) continue;
                    
                    if (entry.AnchorMin != NegativeVector2) target.anchorMin = entry.AnchorMin;
                    if (entry.AnchorMax != NegativeVector2) target.anchorMax = entry.AnchorMax;
                    if (entry.AnchoredPosition != NegativeVector2) target.anchoredPosition = entry.AnchoredPosition;
                    if (entry.SizeDelta != NegativeVector2) target.sizeDelta = entry.SizeDelta;
                }
            }
        }

#if UNITY_EDITOR
        private List<byte> GetProfileIds
        {
            get
            {
                if (_profiles.Length == 0) return new List<byte> {0};
                
                var list = new List<byte>();

                for (byte i = 0; i < _profiles.Length; i++)
                {
                    list.Add(i);
                }

                return list;
            }
        }

        private void Update()
        {
            if (_profiles.Length == 0) return;
            if (_currentProfileId >= _profiles.Length) return;

            UpdateProfile(_profiles[_currentProfileId]);
        }
#endif

        [Serializable]
        public sealed class RectTransformProfile
        {
            [SerializeField] private ProfileEntry[] _entries = new ProfileEntry[0];

            public ProfileEntry[] Entries => _entries;

            [Serializable]
            public sealed class ProfileEntry
            {
                [SerializeField] private RectTransform[] _targets = new RectTransform[0];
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

        private static Vector2 NegativeVector2 => new Vector2(-1, -1);
    }
}
