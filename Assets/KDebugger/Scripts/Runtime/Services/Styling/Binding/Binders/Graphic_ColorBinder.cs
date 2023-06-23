using System;
using KDebugger.Plugins.TriInspector;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Styling.Binding
{
    [Serializable]
    public sealed class Graphic_ColorBinder : BinderBaseWith<Graphic>
    {
        [HideLabel] [ColorUsage(false)]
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
            
            component.color = new Color(_color.r, _color.g, _color.b, component.color.a);
        }
        
        protected override void OnUnbind(Graphic component)
        {
        }
    }
}