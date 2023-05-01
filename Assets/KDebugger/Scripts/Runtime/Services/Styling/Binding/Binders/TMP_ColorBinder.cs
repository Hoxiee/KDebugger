using System;
using KDebugger.Plugins.TriInspector;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.Styling.Binding
{
    [Serializable]
    public sealed class TMP_ColorBinder : BinderBaseWith<TextMeshProUGUI>
    {
        [HideLabel]
        [SerializeField] private Color _color;
        
        public override object Clone()
        {
            return new TMP_ColorBinder
            {
                _color = _color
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
            
            Component.color = _color;
        }
        
        protected override void OnUnbind()
        {
        }
    }
}