using System;
using KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.UI.Components.UI;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KColorCmd : KDataBoundCmd
    {
        // [SerializeField] private Button _button;
        [SerializeField] private Image _colorPreview;

        [Header("Components")]
        [SerializeField] private KSwitch _realTimeUpdateSwitch;
        [SerializeField] private KColorPicker _colorPicker;
        [SerializeField] private RectTransform _buttonContainer;
        
        private Button _blockerButton;
        private Color _prevColor;
        
        private bool IsRealTimeUpdate => _realTimeUpdateSwitch.IsOn;
        
        public override bool CanBind(Type type)
        {
            return type == typeof(Color) || type == typeof(Color32);
        }

        protected override void OnBind(Type type)
        {
            var value = (Color) Property.GetValue();

            _realTimeUpdateSwitch.SetValue(false, true, true);
            
            UpdateUpdateType();

            _colorPreview.color = value;
            _prevColor = value;
            
            _realTimeUpdateSwitch.OnValueChanged += _ => UpdateUpdateType();
            
            _colorPicker.AddCancelCallback(() =>
            {
                Context.Hide();
            });
            
            _colorPicker.AddApplyCallback(() =>
            {
                Context.Hide();
            });
            
            Context.OnShow += () =>
            {
                _colorPicker.SetColor(_prevColor);
            };
        }
        
        protected override void OnValueChanged(object newValue)
        {
            var color = (Color) newValue;
            
            if (color == _prevColor) return;

            _colorPicker.SetOriginalColor(color);
            _colorPicker.SetColor(color);
            _colorPreview.color = color;
            _prevColor = color;
        }
        
        private void UpdateColor(Color color)
        {
            if (color == _prevColor) return;
            
            SetValue(color);
            
            _colorPicker.SetOriginalColor(color);
            _colorPreview.color = color;
            _prevColor = color;
        }
        
        private void UpdateUpdateType()
        {
            if (IsRealTimeUpdate)
            {
                _buttonContainer.gameObject.SetActive(false);

                _colorPicker.ColorChanged -= UpdateColor;
                _colorPicker.ColorSelected += UpdateColor;
                
                if (_colorPicker.RInput) _colorPicker.RInput.onValueChanged.AddListener(_colorPicker.SetR);
                if (_colorPicker.GInput) _colorPicker.GInput.onValueChanged.AddListener(_colorPicker.SetG);
                if (_colorPicker.BInput) _colorPicker.BInput.onValueChanged.AddListener(_colorPicker.SetB);
                if (_colorPicker.AInput) _colorPicker.AInput.onValueChanged.AddListener(_colorPicker.SetA);
                if (_colorPicker.HEXAInput) _colorPicker.HEXAInput.onValueChanged.AddListener(_colorPicker.SetHEXA);

                if (_blockerButton) _blockerButton.interactable = true;
            }
            else
            {
                _buttonContainer.gameObject.SetActive(true);

                _colorPicker.ColorSelected -= UpdateColor;
                _colorPicker.ColorChanged += UpdateColor;
                
                if (_colorPicker.RInput) _colorPicker.RInput.onValueChanged.RemoveListener(_colorPicker.SetR);
                if (_colorPicker.GInput) _colorPicker.GInput.onValueChanged.RemoveListener(_colorPicker.SetG);
                if (_colorPicker.BInput) _colorPicker.BInput.onValueChanged.RemoveListener(_colorPicker.SetB);
                if (_colorPicker.AInput) _colorPicker.AInput.onValueChanged.RemoveListener(_colorPicker.SetA);
                if (_colorPicker.HEXAInput) _colorPicker.HEXAInput.onValueChanged.RemoveListener(_colorPicker.SetHEXA);
                
                if (_blockerButton) _blockerButton.interactable = false;
            }
        }
    }
}