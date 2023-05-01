using System;
using KDebugger.Plugins.TriInspector;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Styling.Binding
{
    [DeclareHorizontalGroup("Group", Sizes = new float[] { 120 })]
    [Serializable]
    public sealed class Image_ColorWithSpriteBinder : BinderBaseWith<Image>
    {
        [GroupNext("Group")]
        [HideLabel]
        [SerializeField] private Sprite _sprite;
        
        [HideLabel]
        [SerializeField] private Color _color = Color.white;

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