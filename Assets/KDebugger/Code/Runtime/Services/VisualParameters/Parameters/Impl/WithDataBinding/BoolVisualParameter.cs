using System;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Components;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.VisualParameters.Parameters.Impl.WithDataBinding
{
    public class BoolVisualParameter : VisualParameter<bool>
    {
        [SerializeField] private Switch _switch;
        
        public override bool CanBind(Type type)
        {
            return type == typeof(bool);
        }

        protected override void OnSetup(Type specificType)
        {
            _switch.OnValueChanged += v => SetValue(v, true);
        }

        protected override void OnVisualize(bool value)
        {
            _switch.SetValue(value, true);
        }

        protected override void OnReadOnly()
        {
            _switch.GetComponent<Button>().interactable = false;
        }

        protected override void OnEditable()
        {
            _switch.GetComponent<Button>().interactable = true;
        }
    }
}