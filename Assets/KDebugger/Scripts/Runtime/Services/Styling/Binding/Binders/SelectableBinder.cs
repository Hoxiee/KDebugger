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
    public sealed class SelectableBinder : BinderBaseWith<Selectable>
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
        [HideLabel]
        [SerializeField] private Color _normal = Color.white;
        
        [HideLabel]
        [SerializeField] private Color _highlighted = new Color32(245, 245, 245, 255);
        
        [HideLabel]
        [SerializeField] private Color _pressed = new Color32(200, 200, 200, 255);
        
        [HideLabel]
        [SerializeField] private Color _selected = new Color32(245, 245, 245, 255);
        
        [HideLabel]
        [SerializeField] private Color _disabled = new Color32(200, 200, 200, 128);

        public override object Clone()
        {
            return new SelectableBinder
            {
                _normal = _normal,
                _highlighted = _highlighted,
                _pressed = _pressed,
                _selected = _selected,
                _disabled = _disabled,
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
            
            var oldColors = Component.colors;
            
            Component.colors = new ColorBlock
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
        
        protected override void OnUnbind()
        {
        }
    }
}