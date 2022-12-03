using System;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KColorCmd : KDataBoundCmd
    {
        [Header("Components")]
        [SerializeField] private Button _button;
        [SerializeField] private Image _colorVisualize;

        private Color _prevColor;

        private void UpdateColor(Color color)
        {
            if (color == _prevColor) return;
            
            UpdateValue(color);
            
            Refresh();
        }

        protected override void OnBind(Type type)
        {
            _prevColor = (Color) Property.GetValue();

            _button.onClick.AddListener(() =>
            {
                ColorPicker.Create(_prevColor, "Select color", null, UpdateColor, true);
            });
        }

        protected override void OnValueUpdated(object newValue)
        {
            var color = (Color) newValue;

            _colorVisualize.color = color;
            _prevColor = color;
        }

        public override bool CanBind(Type type)
        {
            return type == typeof(Color) || type == typeof(Color32);
        }
    }
}