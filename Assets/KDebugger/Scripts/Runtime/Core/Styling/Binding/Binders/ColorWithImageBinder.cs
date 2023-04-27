using System;
using KDebugger.Plugins.TriInspector;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Core.Styling.Binding
{
    [DeclareHorizontalGroup("Group", Sizes = new float[] { 120 })]
    [Serializable]
    public sealed class ColorWithImageBinder : BinderBaseWith<Image>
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