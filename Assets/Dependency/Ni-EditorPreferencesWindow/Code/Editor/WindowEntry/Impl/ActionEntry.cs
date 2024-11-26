using System;
using System.ComponentModel;
using NiGames.Essentials.Editor;
using NiGames.Essentials.Tabs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace NiGames.EditorPreferencesWindow
{
    [Serializable]
    [Category("")]
    [DisplayName("Action")]
    internal class ActionEntry : IEditorPreferencesWindowEntry
    {
        [SerializeField] protected string Title;
        [SerializeField] protected string Tooltip;
        [SerializeField] protected EditorIcon Icon;
        
        [Space]
        [SerializeField] protected UnityEvent Event;

        public VisualElement CreateButton(TabSystem tabSystem, VisualElement contentContainer)
        {
            var enabled = Event != null && Event.GetPersistentEventCount() > 0;
            var tabButton = TabEntry.CreateTabButtonElement(Title, Tooltip, Icon, enabled);

            var icon = EditorPreferencesWindowIcons.Invoke;
            TabEntry.AddSubButtonToTab(tabButton, "invoke", "Invoke Action", icon, _ =>
            {
                Event.Invoke();
            }, separateButtons: false);
            
            return tabButton.Root;
        }
        
        public VisualElement CreateContent(VisualElement sidebarContainer)
        {
            return null;
        }
    }
}