using System;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Core.Styling.Binding
{
    [Serializable]
    public sealed class ColorWithImageBinder : BinderBaseWith<Image>
    {
        [SerializeField] private Color _color;
        [SerializeField] private Sprite _image;
        
        protected override void OnInit()
        {
            if (!HasComponent) return;
        }
        
        protected override void OnDispose()
        {
            if (!HasComponent) return;
        }
        
        protected override void OnBind()
        {
            if (!Component) return;

            Component.color = _color;
            Component.sprite = _image;
        }
    }
}