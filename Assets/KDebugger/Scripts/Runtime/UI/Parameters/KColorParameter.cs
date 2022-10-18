using System;
using KDebugger.UI.Parameters.Base;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.UI.Parameters
{
    public sealed class KColorParameter : KBaseParameter
    {
        [Header("Components")]
        [SerializeField] private Button _openColorSelector;
        [SerializeField] private Image _colorSelector;
        [SerializeField] private TextMeshProUGUI _colorValueText;

        public override event Action<object> ValueChanged;

        /// <summary>
        /// Setup parameter with default value
        /// <remarks>Value must be a <b>Color</b></remarks>
        /// </summary>
        /// <param name="defaultValue"></param>
        public override void Setup(object defaultValue)
        {
            if (defaultValue is Color colorValue)
            {
                _colorSelector.color = colorValue;
            }
            else
            {
                _colorSelector.color = Color.black;
            }

            _colorValueText.SetText(ColorUtility.ToHtmlStringRGBA(_colorSelector.color));

            _openColorSelector.onClick.AddListener(() =>
            {
                ColorPicker.Create(GetValue() is Color ? (Color) GetValue() : Color.black, "Select color", null, 
                    clr => _colorSelector.color = clr, true);
            });

            ValueChanged?.Invoke(GetValue());
        }

        /// <summary>
        /// Color <b>GetValue()</b> implementation
        /// </summary>
        /// <returns>Object with a <b>Color</b> type</returns>
        public override object GetValue()
        {
            return _colorSelector.color;
        }

        /// <summary>
        /// Set Color value
        /// </summary>
        /// <param name="value"></param>
        public void SetValue(Color value)
        {
            _colorSelector.color = value;
            
            ValueChanged?.Invoke(GetValue());
        }
    }
}