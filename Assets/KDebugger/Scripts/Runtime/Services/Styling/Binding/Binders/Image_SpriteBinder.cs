using System;
using KDebugger.Plugins.TriInspector;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Styling.Binding
{
    [Serializable]
    public sealed class Image_SpriteBinder : BinderBaseWith<Image>
    {
        [HideLabel]
        [SerializeField] private Sprite _sprite;

        protected override void OnInit()
        {
        }
        
        protected override void OnDispose()
        {
        }
        
        protected override void OnBind(Image component)
        {
            if (!component) return;
            
            component.sprite = _sprite;
        }

        protected override void OnUnbind(Image component)
        {
        }
    }
}