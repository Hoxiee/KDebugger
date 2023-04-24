using System;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Core.Styling.Binding
{
    [Serializable]
    public sealed class ColorBinder : BinderBaseWith<Image>
    {
        [SerializeField] private Color _color = Color.white;
        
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
            
            Component.color = _color;
        }
    }
}