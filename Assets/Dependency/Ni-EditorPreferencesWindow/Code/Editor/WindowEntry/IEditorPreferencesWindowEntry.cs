using NiGames.Essentials.Tabs;
using UnityEngine.UIElements;

namespace NiGames.EditorPreferencesWindow
{
    public interface IEditorPreferencesWindowEntry
    {
        VisualElement CreateButton(TabSystem tabSystem, VisualElement contentContainer);
        VisualElement CreateContent(VisualElement sidebarContainer);

        // (VisualElement TabButton, VisualElement TabContent) CreateEntryElement(TabSystem tabSystem, VisualElement sidebarContainer, VisualElement contentContainer);
    }
}