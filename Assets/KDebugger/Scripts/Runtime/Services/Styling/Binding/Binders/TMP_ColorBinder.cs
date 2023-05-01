using System;
using KDebugger.Plugins.TriInspector;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.Styling.Binding
{
    [Serializable]
    public sealed class TMP_ColorBinder : BinderBaseWith<TextMeshProUGUI>
    {
        [HideLabel]
        [SerializeField] private Color _color;

        protected override void OnInit()
        {
        }
        
        protected override void OnDispose()
        {
        }
        
        protected override void OnBind(TextMeshProUGUI component)
        {
            if (!component) return;
            
            component.color = _color;
        }

        protected override void OnUnbind(TextMeshProUGUI component)
        {
        }
    }
}