using System;
using KDebugger.Packages.KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Packages.KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KColorCmd : KDataBoundCmd
    {
        [Header("Components")]
        [SerializeField] private Button _button;
        [SerializeField] private Image _colorVisualize;

        private Color _prevColor;

        public override bool CanBind(Type type)
        {
            return type == typeof(Color) || type == typeof(Color32);
        }

        protected override void OnBind(Type type)
        {
            _prevColor = (Color)Property.GetValue();
            
            // _button.onClick.AddListener(() =>
            // {
            //     ColorPicker.Create(_prevColor, "Select color", null, UpdateColor, true);
            // });

            _colorVisualize.color = _prevColor;
        }
        
        protected override void OnValueChanged(object newValue)
        {
            var color = (Color) newValue;
            
            if (color == _prevColor) return;

            _colorVisualize.color = color;
            
            _prevColor = color;
        }

        private void UpdateColor(Color color)
        {
            if (color == _prevColor) return;
            
            SetValue(color);

            _colorVisualize.color = color;

            _prevColor = color;
        }
    }
}