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
        }

        public override object GetValue() => _toggle.isOn;
    }
}