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
        [SerializeField] private TMP_InputField _readOnlyField;
        
        public override bool CanBind(Type type)
        {
            return type == typeof(string);
        }
        
        protected override void OnSetup(Type specificType)
        {
            _inputField.onDeselect.AddListener(SetValue);
        }
        
        protected override void OnVisualize(string value)
        {
            if (IsReadOnly)
            {
                _readOnlyField.SetTextWithoutNotify(value);
            }
            else
            {
                _inputField.text = value;
            }
        }

        protected override void OnEditable()
        {
            _inputField.gameObject.SetActive(true);
            _readOnlyField.gameObject.SetActive(false);
        }

        protected override void OnReadOnly()
        {
            _inputField.gameObject.SetActive(false);
            _readOnlyField.gameObject.SetActive(true);
        }
    }
}