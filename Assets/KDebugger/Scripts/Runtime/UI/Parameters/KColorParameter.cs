using KDebugger.UI.Parameters.Base;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.UI.Parameters
{
    public sealed class KColorParameter : KBaseParameter
    {
        [Header("Components")]
        [SerializeField] private Button _openColorSelector;
        [SerializeField] private Image _colorSelector;
        [SerializeField] private TextMeshProUGUI _colorValueText;

        public override void Setup(object defaultValue)
        {
            if (defaultValue is Color colorValue)
            {
                _colorSelector.color = colorValue;
            }
            else
            {
                _colorSelector.color = Color.black;
            }

            _colorValueText.SetText(ColorUtility.ToHtmlStringRGBA(_colorSelector.color));

            _openColorSelector.onClick.AddListener(() =>
            {
                ColorPicker.Create(GetValue() is Color ? (Color) GetValue() : Color.black, "Select color", null, 
                    clr => _colorSelector.color = clr, true);
            });
        }

        public override object GetValue() => _colorSelector.color;
    }
}