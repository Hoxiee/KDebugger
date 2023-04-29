using System;
using KDebugger.Plugins.TriInspector;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.Styling.Binding
{
    [Serializable]
    public sealed class TMP_TextBinder : BinderBaseWith<TextMeshProUGUI>
    {
        [HideLabel]
        [SerializeField] private string _value;
        
        public override object Clone()
        {
            return new TMP_TextBinder
            {
                _value = _value,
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
            
            Component.SetText(_value);
        }
        
        protected override void OnUnbind()
        {
        }
    }
}