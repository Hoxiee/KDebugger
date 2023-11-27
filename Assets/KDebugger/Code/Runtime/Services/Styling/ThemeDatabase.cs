using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.ShizoGames.ShizoUtility;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Styling.Binding;
using KDebugger.Workflow;
using UnityEngine;
using JetBrains.Annotations;

namespace KDebugger.Services.Styling
{
    [HideMonoScript]
    [CreateAssetMenu(menuName = MenuPaths.ROOT + "Styling/Theme Database", fileName = "New ThemeDatabase", order = MenuPaths.ITEM_ORDER_STYLING)]
    public sealed class ThemeDatabase : DebugScriptableObject, IDebugService
    {
        [ValidateInput("Editor_Validation_Name")]
        [SerializeField] private string _name;
        
        [Dropdown("EditorProp_Dropdown_ThemeList")]
        [ValidateInput("Editor_Validation_CurrentTheme")]
        [OnValueChanged("Editor_RefreshAll")]
        [SerializeField] private Theme _currentTheme;
        
        [InlineProperty, HideLabel]
        [OnValueChanged("Editor_RefreshAll")]
        [SerializeField] private ThemeDefinition _definition = new ThemeDefinition();
        
        [ValidateInput("Editor_Validation_Themes")]
        [ListDrawerSettings(Draggable = false, HideAddButton = true, HideRemoveButton = true)]
        [SerializeField, ReadOnly, ShowInEditMode] private List<Theme> _themes = new List<Theme>();
        
        public event Action<Theme> ThemeChanged;
        
        public string Name => _name;
        public Theme CurrentTheme => _currentTheme;
        
        public ThemeDefinition Definition => _definition;
        public IReadOnlyList<Theme> Themes => _themes;
        
        [PublicAPI]
        public bool TrySetTheme(string theme)
        {
            var result = _themes.FirstOrDefault(t => t.Name == theme);

            if (result)
            {
                _currentTheme = result;
                
                ThemeChanged?.Invoke(_currentTheme);
                
                return true;
            }
            
            return false;
        }
        
        [PublicAPI]
        public bool TrySetTheme(Theme theme)
        {
            if (ThemeBelongsThisDatabase(theme))
            {
                var index = _themes.IndexOf(theme);
                
                _currentTheme = _themes[index];
                
                ThemeChanged?.Invoke(_currentTheme);
                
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

        #region EDITOR - UNITY
        
#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!UnityEditor.EditorApplication.isPlaying) return;
            
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
        
        #endregion
        
        #region EDITOR - TRI INSPECTOR
        
#if UNITY_EDITOR
        [UsedImplicitly]
        private TriDropdownList<Theme> EditorProp_Dropdown_ThemeList
        {
            get
            {
                var list = new TriDropdownList<Theme>();
                
                foreach (var theme in _themes)
                {
                    list.Add(theme.Name, theme);
                }
                
                return list;
            }
        }
        
        [UsedImplicitly]
        internal void Editor_RefreshAll()
        {
            Editor_RefreshAllThemes();
            Editor_RefreshAllBinders();
        }
        
        [UsedImplicitly]
        internal void Editor_RefreshAllThemes()
        {
            foreach (var theme in _themes)
            {
                theme.Editor_Refresh();
            }
        }
        
        [UsedImplicitly]
        internal void Editor_RefreshAllBinders()
        {
            var allThemeBinders = Resources.FindObjectsOfTypeAll<ThemeBinder>();

            foreach (var themeBinder in allThemeBinders)
            {
                themeBinder.Editor_Refresh();
            }
        }
        
        [UsedImplicitly]
        private TriValidationResult Editor_Validation_Name()
        {
            if (string.IsNullOrEmpty(_name))
            {
                return TriValidationResult.Warning("Name cannot be empty");
            }
            
            foreach (var database in AssetDatabaseUtility.LoadAllAssetsWithType<ThemeDatabase>(typeof(ThemeDatabase)))
            {
                if (this != database && database._name == _name)
                {
                    return TriValidationResult.Error("This name is already used in another theme database");
                }
            }
            
            return TriValidationResult.Valid;
        }
        
        [UsedImplicitly]
        private TriValidationResult Editor_Validation_CurrentTheme()
        {
            if (!_currentTheme || _currentTheme.AttachedDatabase != this)
            {
                _currentTheme = null;
            }
            
            return TriValidationResult.Valid;
        }
        
        [UsedImplicitly]
        private TriValidationResult Editor_Validation_Themes()
        {
            foreach (var theme in _themes.ToArray())
            {
                if (!theme)
                {
                    _themes.Remove(theme);
                }
            }
            
            _themes.Clear();
            
            foreach (var theme in AssetDatabaseUtility.LoadAllAssetsWithType<Theme>(typeof(Theme)))
            {
                if (theme.AttachedDatabase == this)
                {
                    if (_themes.Contains(theme))
                    {
                        var index = _themes.IndexOf(theme);
                
                        _themes[index] = theme;
                    }

                    _themes.Add(theme);
                }
            }
            
            return TriValidationResult.Valid;
        }
#endif
        
        #endregion
        
        [Serializable]
        public sealed class ThemeDefinition
        {
            [ListDrawerSettings(AlwaysExpanded = true)]
            [ValidateInput("Editor_Validation_Entries")]
            [SerializeField] private List<Entry> _entries = new List<Entry>();
            
            public IReadOnlyList<Entry> Entries => _entries;

            #region EDITOR - TRI INSPECTOR

#if UNITY_EDITOR
            [UsedImplicitly]
            private TriValidationResult Editor_Validation_Entries()
            {
                var emptyEntries = _entries.Where(t => string.IsNullOrEmpty(t.ID)).ToArray();
                
                if (emptyEntries.Any())
                {
                    return TriValidationResult.Warning($"List contains {emptyEntries.Length.ToString()} entries with empty ID");
                }

                var guidDuplicates = _entries
                    .GroupBy(x => new { x.GUID })
                    .Where(g => g.Count() > 1)
                    .SelectMany(t => t)
                    .ToArray();

                if (guidDuplicates.Any())
                {
                    var entriesToReplace = guidDuplicates.Skip(1).Reverse();
                    
                    foreach (var entry in entriesToReplace)
                    {
                        entry.Editor_Reset();
                    }
                }
                
                var hasIdDuplicates = _entries
                    .GroupBy(x => new { x.ID })
                    .Any(g => g.Count() > 1);
                
                if (hasIdDuplicates)
                {
                    return TriValidationResult.Error("List contains conflicting entries");
                }

                if (_entries.Any(t => t.Type == null))
                {
                    return TriValidationResult.Error("List contains entry with incorrect type");
                }
                
                return TriValidationResult.Valid;
            }
#endif

            #endregion
            
            [DeclareHorizontalGroup("Group", Sizes = new float[] { 0, 200 })]
            [Serializable]
            public sealed class Entry
            {
                [field: SerializeField, HideInInspector] public string GUID { get; private set; }
                
                [GroupNext("Group")]
                [HideLabel]
                [ValidateInput("Editor_Validation_TryGenerateGUID")]
                [SerializeField] private string _id = string.Empty;
                
                [HideLabel]
                [KDebugger.Plugins.TriInspector.Dropdown("EditorProp_Dropdown_BinderTypes", ValidationMessageType = TriMessageType.None)]
                [SerializeField] private string _type = string.Empty;
                
                public string ID => _id;
                public Type Type => string.IsNullOrEmpty(_type) ? null : Type.GetType(_type, throwOnError: false);
                
                #region EDITOR - TRI INSPECTOR
                
#if UNITY_EDITOR
                [UsedImplicitly]
                private TriDropdownList<string> EditorProp_Dropdown_BinderTypes
                {
                    get
                    {
                        var list = new TriDropdownList<string>();
                        
                        foreach (var type in typeof(BinderBase).Assembly.GetTypes())
                        {
                            if (!type.IsSubclassOf(typeof(BinderBase)) || type.IsGenericType || type.IsAbstract) continue;
                            
                            var displayName = type.Name.EndsWith("Binder")
                                ? type.Name.Substring(0, type.Name.Length - 6)
                                : type.Name;
                            
                            displayName = StringUtility.DivideIntoWordsByCapitalLetters(displayName, new[]
                            {
                                new KeyValuePair<string, string>("_ ", "/"),
                                new KeyValuePair<string, string>("_", "/"),
                                new KeyValuePair<string, string>(" And ", ", "),
                                new KeyValuePair<string, string>(" With ", " + "),
                            });
                            
                            list.Add(displayName, type.AssemblyQualifiedName);
                        }
                        
                        return list;
                    }
                }
                
                [UsedImplicitly]
                private TriValidationResult Editor_Validation_TryGenerateGUID()
                {
                    if (string.IsNullOrEmpty(GUID))
                    {
                        Editor_GenerateGUID();
                    }
                    
                    return TriValidationResult.Valid;
                }
                
                [UsedImplicitly]
                internal void Editor_Reset()
                {
                    _id = string.Empty;
                    _type = string.Empty;
                    
                    Editor_GenerateGUID();
                }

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