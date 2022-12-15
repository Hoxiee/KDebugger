using System;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Systems.ParameterSystem.Parameters
{
    public sealed class KBoolParameter : KParameterBase
    {
        [Header("Components")]
        [SerializeField] private Toggle _toggle;

        /// <summary>
        /// Setup parameter with default value
        /// <remarks>Value must be a <b>bool</b></remarks>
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
            
            if (defaultValue is bool value)
            {
                _toggle.isOn = value;
            }
            else
            {
                _toggle.isOn = false;
            }
            
            SetValue(defaultValue, true);

            _toggle.onValueChanged.AddListener(val => SetValue(val));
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
        /// Bool <b>GetValue()</b> implementation
        /// </summary>
        /// <returns>Object with the <b>bool</b> type</returns>
        public override object GetValue()
        {
            return _toggle.isOn;
        }

        /// <summary>
        /// Bool <b>SetValue()</b> implementation
        /// </summary>
        /// <param name="newValue">Object with the <b>bool</b> type</param>
        /// <param name="silent"></param>
        public override void SetValue(object newValue, bool silent = false)
        {
            if (newValue is bool value)
            {
                _toggle.isOn = value;
                
                if (!silent) OnValueChanged();
            }
        }
    }
}