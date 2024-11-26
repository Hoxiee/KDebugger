using NiGames.Essentials;
using NiGames.Essentials.Editor;
using UnityEngine;

namespace NiGames.EditorPreferencesWindow
{
    [CreateAssetMenu(fileName = "EditorPreferencesWindowData", menuName = "EditorPreferencesWindowData")]
    public class EditorPreferencesWindowData : ScriptableObject
    {
        [SerializeField] private string _title;
        [SerializeField] private EditorIcon _icon;
        
        [Space]
        [SerializeField, Range(0, 1000)] private int _minSidebarSize = 225;
        
        [Space]
        [SerializeReference, Reference] public IEditorPreferencesWindowEntry[] Entries;
        
        public string Title => _title;
        public Texture Icon => _icon.GetTexture();
        
        public int MinSidebarSize => _minSidebarSize;
    }
}