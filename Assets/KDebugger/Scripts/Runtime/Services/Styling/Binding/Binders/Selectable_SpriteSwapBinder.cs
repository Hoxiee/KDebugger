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
    public sealed class Selectable_SpriteSwapBinder : BinderBaseWith<Selectable>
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
        [SerializeField] private Sprite _normal;
        
        [HideLabel]
        [SerializeField] private Sprite _highlighted;
        
        [HideLabel]
        [SerializeField] private Sprite _pressed;
        
        [HideLabel]
        [SerializeField] private Sprite _selected;
        
        [HideLabel]
        [SerializeField] private Sprite _disabled;

        protected override void OnInit()
        {
        }
        
        protected override void OnDispose()
        {
        }
        
        protected override void OnBind(Selectable component)
        {
            if (!component) return;
            
            component.transition = Selectable.Transition.SpriteSwap;
            
            component.image.sprite = _normal;
            component.spriteState = new SpriteState
            {
                highlightedSprite = _highlighted,
                pressedSprite = _pressed,
                selectedSprite = _selected,
                disabledSprite = _disabled
            };
        }

        protected override void OnUnbind(Selectable component)
        {
        }
    }
}