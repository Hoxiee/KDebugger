using System;
using KDebugger.Core.Logger;
using UnityEngine.UI;

namespace KDebugger.Core.Styling.Binding
{
    [Serializable]
    public sealed class SelectableBinder : BinderBase
    {
        private Selectable _component;

        public override Type ComponentType => typeof(Selectable);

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

            _component.colors = new ColorBlock
            {
                normalColor = entry.Normal,
                highlightedColor = entry.Highlighted,
                selectedColor = entry.Selected,
                pressedColor = entry.Pressed,
                disabledColor = entry.Disabled
            };
        }
    }
}