using System;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Components;
using KDebugger.Services.VisualParameters.Parameters.Base;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public sealed class BoolVisualParameter : VisualParameterBase<bool>
    {
        [SerializeField] private Switch _switch;
        
        public override bool CanBind(Type type)
        {
            return type == typeof(bool);
        }

        protected override void OnSetup(Type specificType)
        {
            _switch.OnValueChanged += SetValue;
        }

        protected override void OnVisualize(bool value)
        {
            _switch.SetValue(value, true);
        }

        protected override void OnReadOnly()
        {
            _switch.GetComponent<Button>().interactable = false;
        }
    }
}