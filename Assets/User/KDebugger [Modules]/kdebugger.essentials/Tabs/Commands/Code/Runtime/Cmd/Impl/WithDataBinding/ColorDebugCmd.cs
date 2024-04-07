using System;
using KDebugger.Core.Components;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Components;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.Commands.Cmd.Impl.WithDataBinding
{
    public sealed class ColorDebugCmd : DebugCmdWithDataBinding
    {
        [SerializeField] private Button _button;
        [SerializeField] private DebugCmdContext _context;
        [SerializeField] private Image _colorPreview;

        [Header("Components")]
        [SerializeField] private Switch _realTimeUpdateSwitch;
        [SerializeField] private ColorPicker _colorPicker;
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
                _context.Hide();
            });
            
            _colorPicker.AddApplyCallback(() =>
            {
                _context.Hide();
            });
            
            _context.OnShow += () =>
            {
                _colorPicker.SetColor(_prevColor);
            };

            _button.onClick.AddListener(_context.ToggleVisibility);
        }

        protected override void OnVisualize(object value)
        {
            var color = (Color) value;
            
            if (color == _prevColor) return;

            _colorPicker.SetOriginalColor(color);
            _colorPicker.SetColor(color);
            _colorPreview.color = color;
            _prevColor = color;
        }

        private void UpdateColor(Color color)
        {
            if (color == _prevColor) return;
            
            Property.SetValue(color);
            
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