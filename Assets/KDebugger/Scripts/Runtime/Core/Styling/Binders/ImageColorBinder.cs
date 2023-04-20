using System;
using KDebugger.Core.Styling.Binders.Base;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Core.Styling.Binders
{
    [AddComponentMenu(MenuPaths.STYLING + "Binders/Image Color Binder")]
    internal class ImageColorBinder : BaseBinder<Image>
    {
        protected override void Bind(Image component, Theme.ThemeEntry entry)
        {
            switch (entry.Type)
            {
                case Theme.ThemeEntry.DefinitionType.Color:
                    component.color = entry.Normal;
                    break;
                case Theme.ThemeEntry.DefinitionType.ColorWithImage:
                    component.color = entry.Normal;
                    component.sprite = entry.Image;
                    break;
                default:
                    throw new ArgumentException("This type is not supported by this binder.");
            }
        }
    }
}