using System;
using KDebugger.Core.Logger;
using UnityEngine.UI;

namespace KDebugger.Core.Styling.Binding
{
    [Serializable]
    public sealed class ImageBinder : BinderBase
    {
        private Image _component;

        public override Type ComponentType => typeof(Image);

        protected override void OnInit(ThemeBinder binder)
        {
            if (!binder.TryGetComponent(out _component))
            {
                KDebug.Services.Resolve<IDebugLogger>().LogError(_component.GetType().Name, "component not found");
            }
        }
        
        protected override void OnDispose()
        {
        }
        
        protected override void OnBind(Theme.ThemeEntry entry)
        {
            if (!_component) return;
            
            _component.color = entry.Normal;
            
            if (entry.Type == Theme.ThemeEntry.DefinitionType.ColorWithImage)
            {
                _component.sprite = entry.Image;
            }
        }
    }
}