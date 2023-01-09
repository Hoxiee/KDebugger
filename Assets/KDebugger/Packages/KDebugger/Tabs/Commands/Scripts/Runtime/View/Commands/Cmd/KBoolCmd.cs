using System;
using KDebugger.Packages.KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.UI.Components.UI;
using UnityEngine;

namespace KDebugger.Packages.KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KBoolCmd : KDataBoundCmd
    {
        [Header("Components")]
        [SerializeField] private KSwitch _switch;

        private bool _isOn;

        public override bool CanBind(Type type)
        {
            return type == typeof(bool);
        }

        protected override void OnBind(Type type)
        {
            _switch.EnableAnimations = KDebug.Settings.UI.EnableAnimations;
            
            _switch.SetValue((bool) Property.GetValue(), true, true);

            _switch.OnValueChanged += v => SetValue(v);
        }

        protected override void OnValueChanged(object newValue)
        {
            _switch.IsOn = (bool) newValue;
        }
    }
}