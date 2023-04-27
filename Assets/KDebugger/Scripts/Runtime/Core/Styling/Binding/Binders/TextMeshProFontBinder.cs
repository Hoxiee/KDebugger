using System;
using KDebugger.Plugins.TriInspector;
using TMPro;
using UnityEngine;

namespace KDebugger.Core.Styling.Binding
{
    [Serializable]
    public sealed class TextMeshProFontBinder : BinderBaseWith<TextMeshProUGUI>
    {
        [HideLabel]
        [AssetsOnly]
        [SerializeField] private TMP_FontAsset _font;
        
        protected override void OnInit()
        {
        }
        
        protected override void OnDispose()
        {
        }
        
        protected override void OnBind()
        {
            if (!Component) return;

            Component.font = _font;
        }
        
        protected override void OnUnbind()
        {
        }
    }
}