using System;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KBoolCmd : KDataBoundCmd
    {
        [Header("Components")]
        [SerializeField] private Toggle _toggle;

        private void UpdateBool(bool isOn)
        {
            UpdateValue(isOn);
        }

        protected override void OnBind(Type type)
        {
            _toggle.isOn = (bool) Property.GetValue();
            
            _toggle.onValueChanged.AddListener(UpdateBool);
        }

        protected override void OnValueUpdated(object newValue)
        {
            _toggle.isOn = (bool) newValue;
        }

        public override bool CanBind(Type type)
        {
            return type == typeof(bool);
        }
    }
}