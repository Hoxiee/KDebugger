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
        }

        protected override void OnUnbind(TextMeshProUGUI component)
        {
        }
    }
}