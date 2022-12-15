using System;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Systems.ParameterSystem.Parameters
{
    public sealed class KColorParameter : KParameterBase
    {
        [Header("Components")]
        [SerializeField] private Button _openColorSelector;
        [SerializeField] private Image _colorSelector;
        [SerializeField] private TextMeshProUGUI _colorValueText;

        /// <summary>
        /// Setup parameter with default value
        /// <remarks>Value must be a <b>Color</b></remarks>
        /// </summary>
        /// <param name="defaultValue"></param>
        /// <param name="type"></param>
        /// <param name="label"></param>
        public override void Setup(object defaultValue, Type type = null, string label = null)
        {
            if (!string.IsNullOrEmpty(label))
            {
                Label = label;
            }

            defaultValue = defaultValue is Color || defaultValue is Color32 ? defaultValue : Color.clear;

            SetValue(defaultValue, true);

            _openColorSelector.onClick.AddListener(() =>
            {
                ColorPicker.Create((Color) GetValue(), "Select color", null, 
                    clr => _colorSelector.color = clr, true);
            });
        }

        /// <summary>
        /// Checking for the possibility of binding
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public override bool CanBind(Type type)
        {
            return type == typeof(bool);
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
        /// Color <b>SetValue()</b> implementation
        /// </summary>
        /// <param name="newValue">Object with a <b>Color</b> type</param>
        /// <param name="silent"></param>
        public override void SetValue(object newValue, bool silent = false)
        {
            if (newValue is Color || newValue is Color32)
            {
                _colorSelector.color = (Color) newValue;
                _colorValueText.SetText(ColorUtility.ToHtmlStringRGBA(_colorSelector.color));
                
                if (!silent) OnValueChanged();
            }
        }
    }
}