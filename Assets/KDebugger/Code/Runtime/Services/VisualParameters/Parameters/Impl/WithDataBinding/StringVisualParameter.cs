using System;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.VisualParameters.Parameters.Impl.WithDataBinding
{
    public class StringVisualParameter : VisualParameter<string>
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
            _inputField.onDeselect.AddListener(v => SetValue(v));
            _inputField.onEndEdit.AddListener(v => SetValue(v));
            _inputField.onSubmit.AddListener(v => SetValue(v));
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