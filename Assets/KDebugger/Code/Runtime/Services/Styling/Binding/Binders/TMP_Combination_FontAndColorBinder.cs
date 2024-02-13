using System;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.Styling.Binding
{
    [Serializable]
    public sealed class TMP_Combination_FontAndColorBinder : BinderBaseWith<TextMeshProUGUI>
    {
        [SerializeField] private TMP_FontAsset _font;
        [SerializeField] private Color _color = Color.white;
        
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
            component.color = _color;
        }
        
        protected override void OnUnbind(TextMeshProUGUI component)
        {
        }
    }
}