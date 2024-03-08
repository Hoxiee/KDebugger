using System;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Components;
using UnityEngine;

namespace KDebugger.Tabs.Commands.Cmd.Impl.WithDataBinding
{
    public sealed class BoolDebugCmd : DebugCmdWithDataBinding
    {
        [SerializeField] private Switch _switch;
        
        public override bool CanBind(Type type)
        {
            return type == typeof(bool);
        }
        
        protected override void OnSetup(Type specificType)
        {
            _switch.OnValueChanged += v => SetValue(v);
        }
        
        protected override void OnVisualize(object value)
        {
            _switch.SetValue((bool)value, true);
        }
    }
}