using System;
using System.Globalization;
using Kato.KDebugger.Runtime.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger.Tabs.Commands.Context
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class KCmdParam : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private TextMeshProUGUI _paramNameText;
        [SerializeField] private TextMeshProUGUI _paramTypeText;
        
        [Header("Components")]
        [SerializeField] private TMP_InputField _valueInputField;
        [SerializeField] private Toggle _boolField;

        public Type ParamType { get; private set; }

        public event Action<string> ValueChanged;

        // TODO: Rework param system
        public string Value
        {
            get
            {
                if (_valueInputField.gameObject.activeSelf)
                {
                    return _valueInputField.text;
                }

                if (_boolField.gameObject.activeSelf)
                {
                    return _boolField.isOn.ToString();
                }

                return null;
            }
            set
            {
                if (_valueInputField.gameObject.activeSelf)
                {
                    _valueInputField.text = string.IsNullOrEmpty(value) ? _valueInputField.text : value;
                }

                if (_boolField.gameObject.activeSelf)
                {
                    _boolField.isOn = value == "True" || value != "False" && _boolField.isOn;
                }
            }
        }

        private TextMeshProUGUI _placeholder;

        private void Awake()
        {
            _valueInputField.onEndEdit.AddListener(str => ValueChanged?.Invoke(str));
        }
        
        public void Setup(string paramName, Type type)
        {
            ParamType = type;
            
            _paramNameText.SetText(paramName);
            _paramTypeText.SetText(type.Name);
            
            SetupInputField();
        }

        private void SetupInputField()
        {
            _placeholder ??= _valueInputField.placeholder.GetComponent<TextMeshProUGUI>();
            
            _valueInputField.contentType = TMP_InputField.ContentType.Custom;

            if (ParamType == typeof(bool))
            {
                _valueInputField.gameObject.SetActive(false);
                _boolField.gameObject.SetActive(true);

                return;
            }

            _valueInputField.gameObject.SetActive(true);
            _boolField.gameObject.SetActive(false);

            if (ParamType == typeof(string))
            {
                _valueInputField.characterValidation = TMP_InputField.CharacterValidation.None;
                _valueInputField.keyboardType = TouchScreenKeyboardType.Default;
                _valueInputField.lineType = TMP_InputField.LineType.MultiLineNewline;
                _valueInputField.characterLimit = 200;
                _placeholder.SetText("text...");
            }
            else if (ParamType == typeof(char))
            {
                _valueInputField.characterValidation = TMP_InputField.CharacterValidation.None;
                _valueInputField.keyboardType = TouchScreenKeyboardType.Default;
                _valueInputField.lineType = TMP_InputField.LineType.SingleLine;
                _valueInputField.characterLimit = 1;
                _placeholder.SetText("char...");
            }
            else if (KNumberTypesUtility.IsNumber(ParamType))
            {
                var range = KNumberTypesUtility.ValueRanges[ParamType];
                
                if (KNumberTypesUtility.IsInteger(ParamType))
                {
                    _valueInputField.characterValidation = TMP_InputField.CharacterValidation.Integer;
                    _valueInputField.keyboardType = TouchScreenKeyboardType.NumberPad;
                    _valueInputField.text = 0.ToString();
                }
                else if (KNumberTypesUtility.IsDecimal(ParamType))
                {
                    _valueInputField.characterValidation = TMP_InputField.CharacterValidation.Decimal;
                    _valueInputField.keyboardType = TouchScreenKeyboardType.DecimalPad;
                    _valueInputField.text = 0.0.ToString(CultureInfo.InvariantCulture);
                }
                
                _placeholder.SetText($"{range.MinValue}-{range.MaxValue}");
                
                _valueInputField.lineType = TMP_InputField.LineType.MultiLineSubmit;
                _valueInputField.characterLimit = range.MaxValue.ToString(CultureInfo.InvariantCulture).Length;
                
                _valueInputField.onValueChanged.AddListener(ValidateNumber);
                _valueInputField.onEndEdit.AddListener(AddZeroIfEmpty);
            }
            else
            {
                Debug.LogError($"[KDebugger][Cmd] Parameter type \"{ParamType.Name}\" not supported");
            
                return;
            }

            void ValidateNumber(string text)
            {
                if (string.IsNullOrEmpty(text)) return;

                switch (text.Length)
                {
                    case 1 when text[0] == ',':
                    {
                        _valueInputField.text = string.Empty;

                        return;
                    }
                    case > 0 when text[0] == '-':
                    {
                        switch (text.Length)
                        {
                            case 1:
                            {
                                if (KNumberTypesUtility.ValueRanges[ParamType].MinValue >= 0 || text[1] == ',')
                                {
                                    _valueInputField.text = string.Empty;
                                }

                                return;
                            }
                            case > 1 when text[1] == '0':
                            {
                                _valueInputField.text = text.Remove(1, 1);

                                break;
                            }
                        }

                        break;
                    }
                    case > 1 when text[0] == '0':
                    {
                        switch (text[1])
                        {
                            case '0':
                            {
                                _valueInputField.text = text.Remove(1, 1);
                                break;
                            }
                            case ',': return;
                        }

                        break;
                    }
                }
                
                var value = double.Parse(text);

                if (value < KNumberTypesUtility.ValueRanges[ParamType].MinValue)
                {
                    _valueInputField.text = KNumberTypesUtility.ValueRanges[ParamType].MinValue
                        .ToString(CultureInfo.CreateSpecificCulture("es-ES"));
                }
                else if (value > KNumberTypesUtility.ValueRanges[ParamType].MaxValue)
                {
                    _valueInputField.text = KNumberTypesUtility.ValueRanges[ParamType].MaxValue
                        .ToString(CultureInfo.CreateSpecificCulture("es-ES"));
                }
            }

            void AddZeroIfEmpty(string text)
            {
                if (!string.IsNullOrEmpty(text)) return;

                _valueInputField.text = KNumberTypesUtility.IsInteger(ParamType)
                    ? 0.ToString()
                    : 0.0.ToString(CultureInfo.InvariantCulture);
            }
        }
    }
}