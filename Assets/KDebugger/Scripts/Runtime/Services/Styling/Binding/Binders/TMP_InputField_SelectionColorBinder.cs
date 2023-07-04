using System;
using KDebugger.Plugins.TriInspector;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.Styling.Binding
{
    [Serializable]
    public sealed class TMP_InputField_SelectionColorBinder : BinderBaseWith<TMP_InputField>
    {
        [HideLabel]
        [SerializeField] private Color _color = Color.white;
        
        public Color Color => _color;

        protected override void OnInit()
        {
        }
        
        protected override void OnDispose()
        {
        }

        protected override void OnBind(TMP_InputField component)
        {
            if (!component) return;

            component.selectionColor = _color;
        }

        protected override void OnUnbind(TMP_InputField component)
        {
        }
    }
}