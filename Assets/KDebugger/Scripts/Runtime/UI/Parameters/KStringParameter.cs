using System;
using KDebugger.UI.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.UI.Parameters
{
    public sealed class KStringParameter : KBaseParameter
    {
        [Header("Components")]
        [SerializeField] private TMP_InputField _inputField;

        public override event Action<object> ValueChanged;

        /// <summary>
        /// Setup parameter with default value
        /// <remarks>Value must be a <b>string</b></remarks>
        /// </summary>
        /// <param name="defaultValue"></param>
        public override void Setup(object defaultValue)
        {
            _inputField.text = defaultValue.ToString();
            
            ValueChanged?.Invoke(GetValue());
            
            _inputField.onValueChanged.AddListener(val => ValueChanged?.Invoke(val));
        }

        /// <summary>
        /// String <b>GetValue()</b> implementation
        /// </summary>
        /// <returns>Object with a <b>string</b> type</returns>
        public override object GetValue()
        {
            return _inputField.text;
        }

        /// <summary>
        /// Set <b>String</b> value
        /// </summary>
        /// <param name="value"></param>
        public void SetValue(string value)
        {
            _inputField.text = value;
            
            ValueChanged?.Invoke(GetValue());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        public void SetInputType(Type type)
        {
            if (type == typeof(char))
            {
                _inputField.characterLimit = 1;
                _inputField.placeholder.GetComponent<TextMeshProUGUI>().SetText("Enter char...");
            }
            else
            {
                _inputField.characterLimit = 999;
                _inputField.placeholder.GetComponent<TextMeshProUGUI>().SetText("Enter text...");
            }
        }
    }
}