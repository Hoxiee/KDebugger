using System;
using KDebugger.Plugins.TriInspector;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Styling.Binding
{
    [DeclareVerticalGroup("Group")]
    [DeclareHorizontalGroup("Group/Keys")]
    [DeclareHorizontalGroup("Group/Values")]
    [Serializable]
    public sealed class Selectable_ColorTintWithoutAlphaBinder : BinderBaseWith<Selectable>
    {
        [GroupNext("Group/Keys")]
        [HideLabel] [DisplayAsString] [PropertyOrder(0)]
        [ShowInInspector] private string Key1 => "Norm.";
        
        [HideLabel] [DisplayAsString] [PropertyOrder(0)]
        [ShowInInspector] private string Key2 => "High.";
        
        [HideLabel] [DisplayAsString] [PropertyOrder(0)]
        [ShowInInspector] private string Key3 => "Press.";
        
        [HideLabel] [DisplayAsString] [PropertyOrder(0)]
        [ShowInInspector] private string Key4 => "Sel.";
        
        [HideLabel] [DisplayAsString] [PropertyOrder(0)]
        [ShowInInspector] private string Key5 => "Dsbld.";
        
        [GroupNext("Group/Values")]
        [HideLabel] [ColorUsage(false)]
        [SerializeField] private Color _normal = Color.white;
        
        [HideLabel] [ColorUsage(false)]
        [SerializeField] private Color _highlighted = new Color32(245, 245, 245, 255);
        
        [HideLabel] [ColorUsage(false)]
        [SerializeField] private Color _pressed = new Color32(200, 200, 200, 255);
        
        [HideLabel] [ColorUsage(false)]
        [SerializeField] private Color _selected = new Color32(245, 245, 245, 255);
        
        [HideLabel] [ColorUsage(false)]
        [SerializeField] private Color _disabled = new Color32(200, 200, 200, 255);
        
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
            
            component.colors = new ColorBlock
            {
                normalColor = new Color(_normal.r, _normal.g, _normal.b, component.colors.normalColor.a),
                highlightedColor = new Color(_highlighted.r, _highlighted.g, _highlighted.b, component.colors.highlightedColor.a),
                selectedColor = new Color(_selected.r, _selected.g, _selected.b, component.colors.selectedColor.a),
                pressedColor = new Color(_pressed.r, _pressed.g, _pressed.b, component.colors.pressedColor.a),
                disabledColor = new Color(_disabled.r, _disabled.g, _disabled.b, component.colors.disabledColor.a),
                colorMultiplier = component.colors.colorMultiplier,
                fadeDuration = component.colors.fadeDuration
            };
        }
        
        protected override void OnUnbind(Selectable component)
        {
        }
    }
}