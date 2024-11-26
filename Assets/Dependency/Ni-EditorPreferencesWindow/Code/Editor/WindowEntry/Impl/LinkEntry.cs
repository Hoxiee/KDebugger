using System;
using System.ComponentModel;
using NiGames.Essentials.Editor;
using NiGames.Essentials.Tabs;
using UnityEngine;
using UnityEngine.UIElements;

namespace NiGames.EditorPreferencesWindow
{
    [Serializable]
    [Category("")]
    [DisplayName("Link")]
    internal class LinkEntry : IEditorPreferencesWindowEntry
    {
        [SerializeField] protected string Title;
        [SerializeField] protected EditorIcon Icon;
        
        [Space]
        [SerializeField] protected string Link;
        
        public VisualElement CreateButton(TabSystem tabSystem, VisualElement contentContainer)
        {
            var tabButton = TabEntry.CreateTabButtonElement(Title, Link, Icon, !string.IsNullOrEmpty(Link));

            var icon = EditorPreferencesWindowIcons.Open;
            var open = TabEntry.AddSubButtonToTab(tabButton, "open-url", "Open URL", icon, _ =>
            {
                Application.OpenURL(Link);
            }, separateButtons: false);
            
            tabButton.Clickable.RegisterCallback<ContextClickEvent, string>((_, link) =>
            {
                GUIUtility.systemCopyBuffer = link;
            }, Link);
            
            return tabButton.Root;
        }
        
        public VisualElement CreateContent(VisualElement sidebarContainer)
        {
            return null;
        }
    }
}