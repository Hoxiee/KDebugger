using KDebugger.UI.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.UI.Parameters
{
    public sealed class KStringParameter : KBaseParameter
    {
        [Header("Components")]
        [SerializeField] private TMP_InputField _inputField;

        public override void Setup(object defaultValue)
        {
            switch (defaultValue)
            {
                case string stringValue:
                    _inputField.characterLimit = 1;
                    _inputField.placeholder.GetComponent<TextMeshProUGUI>().SetText("Enter text...");
                    _inputField.text = defaultValue.ToString();
                    break;
                case char charValue:
                    _inputField.characterLimit = 999;
                    _inputField.placeholder.GetComponent<TextMeshProUGUI>().SetText("Enter char...");
                    _inputField.text = defaultValue.ToString();
                    break;
                default:
                    _inputField.text = string.Empty;
                    break;
            }
            
            _inputField.text = defaultValue.ToString();
        }

        public override object GetValue()
        {
            return _inputField.text;
        }
    }
}