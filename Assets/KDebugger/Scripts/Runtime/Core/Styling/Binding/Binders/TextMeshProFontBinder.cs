using System;
using TMPro;
using UnityEngine;

namespace KDebugger.Core.Styling.Binding
{
    [Serializable]
    public sealed class TextMeshProFontBinder : BinderBaseWith<TextMeshProUGUI>
    {
        [SerializeField] private TMP_FontAsset _font;
        
        protected override void OnInit()
        {
            if (!HasComponent) return;
        }
        
        protected override void OnDispose()
        {
            if (!HasComponent) return;
        }
        
        protected override void OnBind()
        {
            if (!Component) return;

            Component.font = _font;
        }
    }
}