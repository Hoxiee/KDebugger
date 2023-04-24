using System;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Core.Styling.Binding
{
    [Serializable]
    public sealed class SelectableBinder : BinderBaseWith<Selectable>
    {
        [SerializeField] private ColorBlock _colors;
        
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
            
            Component.colors = _colors;
        }
    }
}