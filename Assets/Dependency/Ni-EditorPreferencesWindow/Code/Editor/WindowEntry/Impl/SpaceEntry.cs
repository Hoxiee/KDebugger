using System;
using System.ComponentModel;
using NiGames.Essentials.Tabs;
using UnityEngine;
using UnityEngine.UIElements;

namespace NiGames.EditorPreferencesWindow
{
    [Serializable]
    [Category("")]
    [DisplayName("Space")]
    internal class SpaceEntry : IEditorPreferencesWindowEntry
    {
        [SerializeField] private int _spaceInPixel = 12;
        
        public VisualElement CreateButton(TabSystem tabSystem, VisualElement contentContainer)
        {
            var space = new VisualElement
            {
                style =
                {
                    height = new StyleLength(_spaceInPixel)
                }
            };
            space.AddToClassList("epw__space");
            
            return space;
        }
        
        public VisualElement CreateContent(VisualElement sidebarContainer)
        {
            return null;
        }
    }
}