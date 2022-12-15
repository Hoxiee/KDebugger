using System;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Systems.ParameterSystem.Parameters
{
    public sealed class KStringParameter : KParameterBase
    {
        [Header("Components")]
        [SerializeField] private TMP_InputField _inputField;

        private Type _type;

        private bool _isString;
        private bool _isChar;

        /// <summary>
        /// Setup parameter with default value
        /// <remarks>Value must be a <b>String</b></remarks>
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
            
            defaultValue = defaultValue is char || defaultValue is string ? defaultValue : string.Empty;
            _type = type != null && type == typeof(char) ? typeof(char) : typeof(string);

            _isString = _type == typeof(string);
            _isChar = _type == typeof(char);
            
            if (_isString)
            {
                _inputField.placeholder.GetComponent<TextMeshProUGUI>().SetText("Enter text...");
            }
            else if (_isChar)
            {
                _inputField.characterLimit = 1;
                _inputField.placeholder.GetComponent<TextMeshProUGUI>().SetText("...");
            }

            _inputField.text = defaultValue.ToString();

            SetValue(defaultValue, true);

            _inputField.onEndEdit.AddListener(v => SetValue(v));
        }

        /// <summary>
        /// Checking for the possibility of binding
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public override bool CanBind(Type type)
        {
            return type == typeof(string) || type == typeof(char);
        }

        /// <summary>
        /// String <b>GetValue()</b> implementation
        /// </summary>
        /// <returns>Object with a <b>String</b> type</returns>
        public override object GetValue()
        {
            return _inputField.text;
        }

        /// <summary>
        /// String <b>SetValue()</b> implementation
        /// </summary>
        /// <param name="newValue">Object with the <b>String</b> type</param>
        /// <param name="silent"></param>
        public override void SetValue(object newValue, bool silent = false)
        {
            _inputField.text = newValue.ToString();
            
            if (!silent) OnValueChanged();
        }
    }
}