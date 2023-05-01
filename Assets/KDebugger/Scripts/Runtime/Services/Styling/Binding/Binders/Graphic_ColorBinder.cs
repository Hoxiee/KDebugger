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

        protected override void OnInit()
        {
        }
        
        protected override void OnDispose()
        {
        }

        protected override void OnBind(MaskableGraphic component)
        {
            if (!component) return;
            
            component.color = _color;
        }

        protected override void OnUnbind(MaskableGraphic component)
        {
        }
    }
}