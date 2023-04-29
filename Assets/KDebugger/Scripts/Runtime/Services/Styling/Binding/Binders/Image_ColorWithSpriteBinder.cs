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

        public override object Clone()
        {
            return new Image_ColorWithSpriteBinder
            {
                _color = _color,
                _sprite = _sprite,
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
            
            Component.sprite = _sprite;
            Component.color = _color;
        }
        
        protected override void OnUnbind()
        {
        }
    }
}