using System;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Styling.Binding
{
    [Serializable]
    public sealed class Selectable_ColorTintBinder : BinderBaseWith<Selectable>
    {
        [SerializeField] private Color _normal = Color.white;
        [SerializeField] private Color _highlighted = new Color32(245, 245, 245, 255);
        [SerializeField] private Color _pressed = new Color32(200, 200, 200, 255);
        [SerializeField] private Color _selected = new Color32(245, 245, 245, 255);
        [SerializeField] private Color _disabled = new Color32(200, 200, 200, 128);

        protected override void OnInit()
        {
        }
        
        protected override void OnDispose()
        {
        }
        
        protected override void OnBind(Selectable component)
        {
            if (!component) return;
            
            component.transition = Selectable.Transition.ColorTint;
            
            var oldColors = component.colors;
            
            component.colors = new ColorBlock
            {
                normalColor = _normal,
                highlightedColor = _highlighted,
                selectedColor = _selected,
                pressedColor = _pressed,
                disabledColor = _disabled,
                colorMultiplier = oldColors.colorMultiplier,
                fadeDuration = oldColors.fadeDuration
            };
        }

        protected override void OnUnbind(Selectable component)
        {
        }
    }
}