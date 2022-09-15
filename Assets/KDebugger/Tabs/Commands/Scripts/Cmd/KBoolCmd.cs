using System;
using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger.Tabs.Commands.Cmd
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

        public override bool CanBind(Type type) => type == typeof(bool);
    }
}