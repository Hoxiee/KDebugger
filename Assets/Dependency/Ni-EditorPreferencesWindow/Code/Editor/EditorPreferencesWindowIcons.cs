using System.Linq;
using UnityEngine;

namespace NiGames.EditorPreferencesWindow
{
    internal class EditorPreferencesWindowIcons : ScriptableObject
    {
        private static EditorPreferencesWindowIcons _instance;
        private static EditorPreferencesWindowIcons Instance => _instance ??= CreateInstance<EditorPreferencesWindowIcons>();

        [SerializeField] private Texture2D[] _icons;
        
        [SerializeField] private Texture2D _add;
        [SerializeField] private Texture2D _collapse;
        [SerializeField] private Texture2D _open;
        [SerializeField] private Texture2D _link;
        [SerializeField] private Texture2D _invoke;
        
        public static Texture2D Add => Instance._add;
        public static Texture2D Collapse => Instance._collapse;
        public static Texture2D Open => Instance._open;
        public static Texture2D Link => Instance._link;
        public static Texture2D Invoke => Instance._invoke;

        public static Texture2D Get(string name)
        {
            return Instance._icons.FirstOrDefault(t => t.name == name);
        }
    }
}