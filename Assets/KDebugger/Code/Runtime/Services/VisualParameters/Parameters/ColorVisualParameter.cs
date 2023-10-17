using System;
using KDebugger.Core.Components;
using KDebugger.Services.VisualParameters.Parameters.Base;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public sealed class ColorVisualParameter : VisualParameterBase<bool>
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

        protected override void OnEditable()
        {
            _openColorSelector.interactable = true;
        }

        protected override void OnReadOnly()
        {
            _openColorSelector.interactable = false;
        }
    }
}