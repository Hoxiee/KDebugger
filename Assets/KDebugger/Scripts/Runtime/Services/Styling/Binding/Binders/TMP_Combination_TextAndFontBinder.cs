using System;
using KDebugger.Plugins.TriInspector;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.Styling.Binding
{
    [DeclareHorizontalGroup("Hor", Sizes = new float[] { 120 })]
    [Serializable]
    public sealed class TMP_Combination_TextAndFontBinder : BinderBaseWith<TextMeshProUGUI>
    {
        [GroupNext("Hor")]
        [HideLabel]
        [AssetsOnly]
        [SerializeField] private TMP_FontAsset _font;
        
        [HideLabel]
        [SerializeField] private string _text;
        
        protected override void OnInit()
        {
        }
        
        protected override void OnDispose()
        {
        }
        
        protected override void OnBind(TextMeshProUGUI component)
        {
            if (!component) return;
            
            component.font = _font;
            component.SetText(_text);
        }
        
        protected override void OnUnbind(TextMeshProUGUI component)
        {
        }
    }
}