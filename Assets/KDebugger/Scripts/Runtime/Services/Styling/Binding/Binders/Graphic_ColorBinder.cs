using System;
using KDebugger.Plugins.TriInspector;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Styling.Binding
{
    [Serializable]
    public sealed class Graphic_ColorBinder : BinderBaseWith<MaskableGraphic>
    {
        [HideLabel]
        [SerializeField] private Color _color = Color.white;

        public override object Clone()
        {
            return new Graphic_ColorBinder
            {
                _color = _color,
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
            
            Component.color = _color;
        }
        
        protected override void OnUnbind()
        {
        }
    }
}