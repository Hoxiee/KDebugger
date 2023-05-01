using System;
using KDebugger.Plugins.TriInspector;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.Styling.Binding
{
    [DeclareToggleGroup("Text")]
    [DeclareToggleGroup("Color")]
    [DeclareToggleGroup("Font")]
    [Serializable]
    public sealed class TMP_CustomBinder : BinderBaseWith<TextMeshProUGUI>
    {
        [GroupNext("Text")]
        [SerializeField] private bool _enableText;
        
        [HideLabel]
        [SerializeField] private string _text = string.Empty;
        
        [GroupNext("Color")]
        [SerializeField] private bool _enableColor;
        
        [HideLabel]
        [SerializeField] private Color _color = Color.white;
        
        [GroupNext("Font")]
        [SerializeField] private bool _enableFont;
        
        [HideLabel]
        [AssetsOnly]
        [SerializeField] private TMP_FontAsset _font;

        public override object Clone()
        {
            return new TMP_CustomBinder
            {
                _enableText = _enableText,
                _text = _text,
                
                _enableColor = _enableColor,
                _color = _color,
                
                _enableFont = _enableFont,
                _font = _font,
            };
        }
        
        protected override void OnInit()
        {
        }
        
        protected override void OnDispose()
        {
        }
        
        protected override void OnBind()
        {
            if (!Component) return;

            if (_enableText)
            {
                Component.SetText(_text);
            }

            if (_enableColor)
            {
                Component.color = _color;
            }

            if (_enableFont && _font)
            {
                Component.font = _font;
            }
        }
        
        protected override void OnUnbind()
        {
        }
    }
}