using System;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Styling.Binding
{
    [Serializable]
    public sealed class Image_ColorWithSpriteBinder : BinderBaseWith<Image>
    {
        [SerializeField] private Sprite _sprite;
        [SerializeField] private Color _color = Color.white;

        public Sprite Sprite => _sprite;
        public Color Color => _color;

        protected override void OnInit()
        {
        }
        
        protected override void OnDispose()
        {
        }
        
        protected override void OnBind(Image component)
        {
            if (!component) return;
            
            component.color = _color;
            component.sprite = _sprite;
        }

        protected override void OnUnbind(Image component)
        {
        }
    }
}