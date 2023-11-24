using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Services.VisualParameters.Parameters.Base;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#if UNITY_2021_2_OR_NEWER
using System.Globalization;
#endif

namespace KDebugger.Services.VisualParameters.Parameters
{
    public sealed class ResolutionVisualParameter : VisualParameterBase<Resolution>
    {
        [SerializeField] private TMP_Dropdown _resolutionDropdown;
        [SerializeField] private TMP_Dropdown _refreshRateDropdown;
        [SerializeField] private Button _submitButton;

        private Dictionary<string, ResolutionDefinition> _resolutions;

        public override bool CanBind(Type type)
        {
            return type == typeof(Resolution);
        }

        protected override void OnSetup(Type specificType)
        {
            _resolutions = new Dictionary<string, ResolutionDefinition>();

            var index = 0;
            foreach (var resolution in Screen.resolutions.Reverse())
            {
                var res = GetResolutionString(resolution);
// #if UNITY_2021_2_OR_NEWER
//                 var hz = resolution.refreshRateRatio.value.ToString(CultureInfo.CurrentCulture);
// #else
#pragma warning disable CS0618 // Type or member is obsolete
                var hz = resolution.refreshRate.ToString();
#pragma warning restore CS0618 // Type or member is obsolete
// #endif

                if (!_resolutions.ContainsKey(res))
                {
                    _resolutions.Add(res, new ResolutionDefinition(resolution.width, resolution.height, index++));
                }

                _resolutions[res].RefreshRates.Add(hz);
            }

            _resolutionDropdown.AddOptions(_resolutions.Keys.ToList());

            _resolutionDropdown.onValueChanged.AddListener(SetupRefreshRateDropdown);
            _submitButton.onClick.AddListener(OnApplyValue);
            
            SetValueSilent(Screen.currentResolution);
        }

        protected override void OnVisualize(Resolution value)
        {
            var res = _resolutions[GetResolutionString(value)];
            
            _resolutionDropdown.SetValueWithoutNotify(res.DropdownIndex);
            
            SetupRefreshRateDropdown(res.DropdownIndex);
            
            var hz =
// #if UNITY_2021_2_OR_NEWER
//                 value.refreshRateRatio.value.ToString(CultureInfo.CurrentCulture);
// #else
#pragma warning disable CS0618 // Type or member is obsolete
                value.refreshRate.ToString();
#pragma warning restore CS0618 // Type or member is obsolete
// #endif
            
            _refreshRateDropdown.SetValueWithoutNotify(res.RefreshRates.IndexOf(hz));
        }

        protected override void OnReadOnly()
        {
            _resolutionDropdown.interactable = false;
            _refreshRateDropdown.interactable = false;
            _submitButton.interactable = false;
        }

        protected override void OnEditable()
        {
            _resolutionDropdown.interactable = true;
            _refreshRateDropdown.interactable = true;
            _submitButton.interactable = true;
        }

        private void SetupRefreshRateDropdown(int index)
        {
            _refreshRateDropdown.ClearOptions();
            _refreshRateDropdown.AddOptions(_resolutions[GetResolutionString(Value)].RefreshRates);
        }

        private void OnApplyValue()
        {
            var res = _resolutions[_resolutionDropdown.captionText.text];

            var resolution = new Resolution
            {
                width = res.Width,
                height = res.Height,
#pragma warning disable CS0618 // Type or member is obsolete
                refreshRate = int.Parse(_refreshRateDropdown.captionText.text),
#pragma warning restore CS0618 // Type or member is obsolete
            };
            
            SetValue(resolution);
        }

        private string GetResolutionString(Resolution resolution)
        {
            return $"{resolution.width.ToString()} x {resolution.height.ToString()}";
        }

        private class ResolutionDefinition
        {
            public readonly int Width;
            public readonly int Height;
            public readonly int DropdownIndex;
            public readonly List<string> RefreshRates = new List<string>();

            public ResolutionDefinition(int width, int height, int dropdownIndex)
            {
                Width = width;
                Height = height;
                DropdownIndex = dropdownIndex;
            }
        }
    }
}