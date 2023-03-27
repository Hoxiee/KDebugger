using System;
using System.Linq;
using System.Text;
using KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KEnumCmd : KDataBoundCmd
    {
        [Header("Components")]
        [SerializeField] private TMP_Dropdown _dropdown;

        private Action<TMP_TextInfo> _onPreRenderTextAction;
        private string[] _enumNames;
        private Type _enumType;
        private int _maxNameLength;
        private string _prevValue;

        public override bool CanBind(Type type)
        {
            return type.IsEnum;
        }

        protected override void OnBind(Type type)
        {
            _enumType = type;
            _enumNames = Enum.GetNames(_enumType);
            
            _maxNameLength = _enumNames
                .Select(@enum => @enum.Length)
                .Prepend(0).Max();

            _dropdown.alphaFadeSpeed = KDebug.Settings.UI.EnableAnimations ? KDebug.Settings.UI.AnimationDuration : 0;
            
            _dropdown.ClearOptions();
            _dropdown.AddOptions(_enumNames.ToList());
            
            var value = Property.GetValue().ToString();
            var valueIndex = _enumNames.ToList().FindIndex(t => t == value);
            
            _dropdown.SetValueWithoutNotify(valueIndex);
            
            AdjustCaptionText();
            
            _prevValue = value;
            
            _onPreRenderTextAction = _ =>
            {
                AdjustCaptionText();

                _dropdown.captionText.OnPreRenderText -= _onPreRenderTextAction;
            };

            _dropdown.captionText.OnPreRenderText += _onPreRenderTextAction;
            
            _dropdown.onValueChanged.AddListener(UpdateValue);
        }

        protected override void OnValueChanged(object newValue)
        {
            var index = Array.IndexOf(_enumNames, newValue.ToString());
            var value = newValue.ToString();

            if (value == _prevValue) return;

            _dropdown.value = index;
            
            AdjustCaptionText();

            _prevValue = value;
        }

        private void UpdateValue(int index)
        {
            if (_enumNames[index] == _prevValue) return;

            SetValue(Enum.Parse(_enumType, _enumNames[index]));
            
            AdjustCaptionText();
            
            _prevValue = _enumNames[index];
        }

        private void AdjustCaptionText()
        {
            var @enum = _enumNames[_dropdown.value];
            var adjustedName = new StringBuilder()
                .Append('\u00A0', _maxNameLength - @enum.Length)
                .Append(@enum);
            
            _dropdown.captionText.SetText(adjustedName.ToString());
        }
    }
}