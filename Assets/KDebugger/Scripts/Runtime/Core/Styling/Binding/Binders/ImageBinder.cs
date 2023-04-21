using System;
using UnityEngine.UI;

namespace KDebugger.Core.Styling.Binding
{
    [Serializable]
    public sealed class ImageBinder : BinderBaseWith<Image>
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
            
            Component.color = entry.Normal;
            
            if (entry.Type == Theme.ThemeEntry.DefinitionType.ColorWithImage)
            {
                Component.sprite = entry.Image;
            }
        }
    }
}