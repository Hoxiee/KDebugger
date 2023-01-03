using System;
using KDebugger.Packages.KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Packages.KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KBoolCmd : KDataBoundCmd
    {
        [Header("Components")]
        [SerializeField] private Toggle _toggle;

        public override bool CanBind(Type type)
        {
            return type == typeof(bool);
        }

        protected override void OnBind(Type type)
        {
            _toggle.isOn = (bool) Property.GetValue();
            
            _toggle.onValueChanged.AddListener(v => SetValue(v));
        }

        protected override void OnValueChanged(object newValue)
        {
            _toggle.isOn = (bool) newValue;
        }
    }
}