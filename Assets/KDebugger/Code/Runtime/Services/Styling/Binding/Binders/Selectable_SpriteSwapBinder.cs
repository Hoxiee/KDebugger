using System;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Styling.Binding
{
    [Serializable]
    public sealed class Selectable_SpriteSwapBinder : BinderBaseWith<Selectable>
    {
        [SerializeField] private Sprite _normal;
        [SerializeField] private Sprite _highlighted;
        [SerializeField] private Sprite _pressed;
        [SerializeField] private Sprite _selected;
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