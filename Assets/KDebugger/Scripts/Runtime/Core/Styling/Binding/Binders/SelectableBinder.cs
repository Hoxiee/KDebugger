using System;
using UnityEngine.UI;

namespace KDebugger.Core.Styling.Binding
{
    [Serializable]
    public sealed class SelectableBinder : BinderBaseWith<Selectable>
    {
        protected override void OnInit()
        {
            if (!HasComponent) return;
        }
        
        protected override void OnDispose()
        {
        }
        
        protected override void OnBind(Theme.ThemeEntry entry)
        {
            if (!Component) return;

            Component.colors = new ColorBlock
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