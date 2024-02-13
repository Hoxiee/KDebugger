using System;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Styling.Binding
{
    [Serializable]
    public sealed class Graphic_ColorWithAlpha : BinderBaseWith<Graphic>
    {
        [SerializeField] private Color _color = Color.white;
        
        public Color Color => _color;
        
        protected override void OnInit()
        {
        }
        
        protected override void OnDispose()
        {
        }
        
        protected override void OnBind(Graphic component)
        {
            if (!component) return;
            
            component.color = _color;
        }
        
        protected override void OnUnbind(Graphic component)
        {
        }
    }
}