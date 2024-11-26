using JetBrains.Annotations;
using UnityEngine.UIElements;

namespace NiGames.EditorPreferencesWindow
{
    [PublicAPI]
    public interface IEditorPreferencesContent
    {
        VisualElement CreateGUI();
    }
}