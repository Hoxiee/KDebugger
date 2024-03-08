using System;
using KDebugger.Core.Components;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.VisualParameters.Parameters.Impl.WithDataBinding
{
    public class ColorVisualParameter : VisualParameter<bool>
    {
        [SerializeField] private Button _openColorSelector;
        [SerializeField] private Image _colorSelector;
        [SerializeField] private TextMeshProUGUI _colorValueText;
        [SerializeField] private ColorPicker _colorPicker;
        
        public override bool CanBind(Type type)
        {
            return type == typeof(Color) || type == typeof(Color32);
        }

        protected override void OnSetup(Type specificType)
        {
            
        }

        protected override void OnVisualize(bool value)
        {
            
        }

        protected override void OnReadOnly()
        {
            _openColorSelector.interactable = false;
        }

        protected override void OnEditable()
        {
            _openColorSelector.interactable = true;
        }
    }
}