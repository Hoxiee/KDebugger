using System;
using KDebugger.Plugins.TriInspector;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.Styling.Binding
{
    [Serializable]
    public sealed class TMP_FontBinder : BinderBaseWith<TextMeshProUGUI>
    {
        [HideLabel]
        [AssetsOnly]
        [SerializeField] private TMP_FontAsset _font;

        public override object Clone()
        {
            return new TMP_FontBinder
            {
                _font = _font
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
            
            Component.font = _font;
        }
        
        protected override void OnUnbind()
        {
        }
    }
}