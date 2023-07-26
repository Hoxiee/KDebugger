using System;
using KDebugger.Services.VisualParameters.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public sealed class StringVisualParameter : VisualParameterBase<string>
    {
        [SerializeField] private TMP_InputField _inputField;

        [Header("Read Only")]
        [SerializeField] private TextMeshProUGUI _readOnlyText;
        
        public override bool CanBind(Type type)
        {
            return type == typeof(string);
        }
        
        protected override void OnSetup(Type specificType)
        {
            if (IsReadOnly)
            {
                _inputField.gameObject.SetActive(false);
                _readOnlyText.gameObject.SetActive(true);
                
                return;
            }
            
            _inputField.onDeselect.AddListener(SetValue);
        }

        protected override void OnVisualize(string value)
        {
            if (IsReadOnly)
            {
                _readOnlyText.SetText(value);
            }
            else
            {
                _inputField.text = value;
            }
        }
    }
}