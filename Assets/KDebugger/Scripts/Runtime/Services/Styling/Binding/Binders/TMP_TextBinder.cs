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
        
        protected override void OnInit()
        {
        }
        
        protected override void OnDispose()
        {
        }
        
        protected override void OnBind(TextMeshProUGUI component)
        {
            if (!component) return;
            
            component.SetText(_value);
        }

        protected override void OnUnbind(TextMeshProUGUI component)
        {
        }
    }
}