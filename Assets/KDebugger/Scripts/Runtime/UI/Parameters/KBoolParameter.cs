using System;
using KDebugger.UI.Parameters.Base;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.UI.Parameters
{
    public sealed class KBoolParameter : KBaseParameter
    {
        [Header("Components")]
        [SerializeField] private Toggle _toggle;

        public override event Action<object> ValueChanged;

        /// <summary>
        /// Setup parameter with default value
        /// <remarks>Value must be a <b>bool</b></remarks>
        /// </summary>
        /// <param name="defaultValue"></param>
        public override void Setup(object defaultValue)
        {
            if (defaultValue is bool value)
            {
                _toggle.isOn = value;
            }
            else
            {
                _toggle.isOn = false;
            }
            
            ValueChanged?.Invoke(GetValue());
        }

        /// <summary>
        /// Bool <b>GetValue()</b> implementation
        /// </summary>
        /// <returns>Object with the <b>bool</b> type</returns>
        public override object GetValue()
        {
            return _toggle.isOn;
        }

        /// <summary>
        /// Set bool value
        /// </summary>
        /// <param name="value"></param>
        public void SetValue(bool value)
        {
            _toggle.isOn = value;
            
            ValueChanged?.Invoke(GetValue());
        }
    }
}