using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Services.Styling.Binding;
using KDebugger.Workflow;
using UnityEngine;
using JetBrains.Annotations;
using KDebugger.Core;
using NiGames.Essentials;

namespace KDebugger.Services.Styling
{
#if KDEBUGGER_DEV
    [CreateAssetMenu(menuName = MenuPaths.INTERNAL + "Theme Database", fileName = "ThemeDatabase", order = MenuPaths.ITEM_ORDER_INTERNAL)]
#endif
    public sealed class ThemeDatabase : DebugScriptableObject
    {
        [SerializeField] private string _name;
        [SerializeField] private Theme _currentTheme;
        [SerializeField] private ThemeDefinition _definition = new ThemeDefinition();
        
        [ReadOnly]
        [SerializeField] private List<Theme> _themes = new List<Theme>();
        
        public event Action<Theme> ThemeChanged;
        
        public string Name => _name;
        public Theme CurrentTheme => _currentTheme;
        
        public ThemeDefinition Definition => _definition;
        public IReadOnlyList<Theme> Themes => _themes;
        
        [PublicAPI]
        public bool TrySetTheme(string theme, bool silent = false)
        {
            var result = _themes.FirstOrDefault(t => t.Name == theme);

            if (result)
            {
                _currentTheme = result;

                if (!silent)
                {
                    ThemeChanged?.Invoke(_currentTheme);
                }

                return true;
            }
            
            return false;
        }
        
        [PublicAPI]
        public bool TrySetTheme(Theme theme, bool silent = false)
        {
            if (ThemeBelongsThisDatabase(theme))
            {
                var index = _themes.IndexOf(theme);
                
                _currentTheme = _themes[index];

                if (!silent)
                {
                    ThemeChanged?.Invoke(_currentTheme);
                }

                return true;
            }
            
            return false;
        }
        
        [PublicAPI]
        public bool TryGetTheme(string themeName, out Theme theme)
        {
            var result = _themes.FirstOrDefault(t => t.Name == themeName);
            
            if (result)
            {
                theme = result;
                
                return true;
            }
            
            theme = null;
            
            return false;
        }
        
        [PublicAPI]
        public bool ThemeBelongsThisDatabase(Theme theme)
        {
            return _themes.Contains(theme);
        }
        
        [PublicAPI]
        public bool ThemeBelongsThisDatabase(string theme)
        {
            return _themes.Any(t => t.Name == theme);
        }

        #region EDITOR
        
#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!UnityEditor.EditorApplication.isPlaying) return;
            
            UnityEditor.EditorUtility.SetDirty(this);
        }
        
        /// <remarks>Method only for Editor!</remarks>
        [UsedImplicitly]
        internal void Editor_RefreshAll()
        {
            Editor_RefreshAllThemes();
            Editor_RefreshAllBinders();
        }
        
        /// <remarks>Method only for Editor!</remarks>
        [UsedImplicitly]
        internal void Editor_RefreshAllThemes()
        {
            foreach (var theme in _themes)
            {
                theme.Editor_Refresh();
            }
        }
        
        /// <remarks>Method only for Editor!</remarks>
        [UsedImplicitly]
        internal void Editor_RefreshAllBinders()
        {
            var allThemeBinders = Resources.FindObjectsOfTypeAll<ThemeBinder>();

            foreach (var themeBinder in allThemeBinders)
            {
                themeBinder.Editor_Refresh();
            }
        }
#endif
        
        #endregion
        
        [Serializable]
        public sealed class ThemeDefinition
        {
            [SerializeField] private List<Entry> _entries = new List<Entry>();
            
            public IReadOnlyList<Entry> Entries => _entries;
            
            [Serializable]
            public sealed class Entry
            {
                [field: SerializeField, HideInInspector] public string GUID { get; private set; }
                
                [SerializeField] private string _id = string.Empty;
                [SerializeField] private string _type = string.Empty;
                
                public string ID => _id;
                public Type Type => string.IsNullOrEmpty(_type) ? null : Type.GetType(_type, throwOnError: false);
                
                #region EDITOR
                
#if UNITY_EDITOR
                // private TriDropdownList<string> EditorProp_Dropdown_BinderTypes
                // {
                //     get
                //     {
                //         var list = new TriDropdownList<string>();
                //         
                //         foreach (var type in typeof(BinderBase).Assembly.GetTypes())
                //         {
                //             if (!type.IsSubclassOf(typeof(BinderBase)) || type.IsGenericType || type.IsAbstract) continue;
                //             
                //             var displayName = type.Name.EndsWith("Binder")
                //                 ? type.Name.Substring(0, type.Name.Length - 6)
                //                 : type.Name;
                //             
                //             displayName = StringUtility.DivideIntoWordsByCapitalLetters(displayName, new[]
                //             {
                //                 new KeyValuePair<string, string>("_ ", "/"),
                //                 new KeyValuePair<string, string>("_", "/"),
                //                 new KeyValuePair<string, string>(" And ", ", "),
                //                 new KeyValuePair<string, string>(" With ", " + "),
                //             });
                //             
                //             list.Add(displayName, type.AssemblyQualifiedName);
                //         }
                //         
                //         return list;
                //     }
                // }
                
                /// <remarks>Method only for Editor!</remarks>
                [UsedImplicitly]
                internal void Editor_Reset()
                {
                    _id = string.Empty;
                    _type = string.Empty;
                    
                    Editor_GenerateGUID();
                }
                
                /// <remarks>Method only for Editor!</remarks>
                [UsedImplicitly]
                private void Editor_GenerateGUID()
                {
                    GUID = UnityEditor.GUID.Generate().ToString();
                }
#endif
                
                #endregion
            }
        }
    }
}