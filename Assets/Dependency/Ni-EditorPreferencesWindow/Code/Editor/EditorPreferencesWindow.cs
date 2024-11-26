using JetBrains.Annotations;
using NiGames.Essentials;
using NiGames.Essentials.Editor;
using NiGames.Essentials.Editor.UI;
using NiGames.Essentials.Tabs;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UIElements.Experimental;

namespace NiGames.EditorPreferencesWindow
{
    [PublicAPI]
    public abstract class EditorPreferencesWindow : EditorWindow
    {
        private const string USS_PATH = "StyleSheets/EditorPreferencesWindow.uss";
        private const string USS_DARK_PATH = "StyleSheets/EditorPreferencesWindow Dark.uss";
        private const string USS_LIGHT_PATH = "StyleSheets/EditorPreferencesWindow Light.uss";
        
        public const string USS_CLASS_NAME = "epw";

        public const string SIDEBAR_CLASS_NAME = USS_CLASS_NAME + "__sidebar";
        public const string SIDEBAR_SCROLL_VIEW_CLASS_NAME = SIDEBAR_CLASS_NAME + "__scroll_view";
        
        public const string TAB_BUTTON_CLASS_NAME = USS_CLASS_NAME + "__tab-button";
        public const string TAB_BUTTON_SELECTED_CLASS_NAME = TAB_BUTTON_CLASS_NAME + "--selected";
        
        [SerializeField] protected EditorPreferencesWindowData WindowData;
        
        protected TabSystem TabSystem = new TabSystem();
        protected TabView TabView;
        
        private bool _isDarkTheme;
        
        private TwoPaneSplitView _splitView;
        private VisualElement _sidebarContainer;
        private VisualElement _contentContainer;
        
        private void OnEnable()
        {
            rootVisualElement.AddStyleSheet(USS_PATH);
            rootVisualElement.AddToClassList(USS_CLASS_NAME);
            
            _isDarkTheme = EditorGUIUtility.isProSkin;
            EditorApplication.update += OnEditorUpdate;
            
            UpdateCurrentThemeStyle();
        }
        
        private void OnDisable()
        {
            EditorApplication.update -= OnEditorUpdate;
        }
        
        private void CreateGUI()
        {
            var root = rootVisualElement;
            
            _splitView = new TwoPaneSplitView(0, WindowData.MinSidebarSize, TwoPaneSplitViewOrientation.Horizontal);
            
            root.Add(_splitView);
            
            var sidebarScrollView = new ScrollView(ScrollViewMode.Vertical) { name = "sidebar" };
            sidebarScrollView.AddToClassList(SIDEBAR_SCROLL_VIEW_CLASS_NAME);
            
            _sidebarContainer = sidebarScrollView.contentContainer;
            _contentContainer = new VisualElement { name = "content" };
            
            _splitView.Add(sidebarScrollView);
            _splitView.Add(_contentContainer);
            
            GenerateTabs();
            
            OnCreateGUI(_sidebarContainer, _contentContainer);
        }
        
        private void GenerateTabs()
        {
            foreach (var entry in WindowData.Entries)
            {
                var tabButton = entry.CreateButton(TabSystem, _contentContainer);
                var tabContent = entry.CreateContent(_sidebarContainer);
                
                _sidebarContainer.Add(tabButton);
                
                if (tabContent != null)
                {
                    _contentContainer.Add(tabContent);
                    
                    TabSystem.Add(tabButton.name, new TabContent(tabContent));
                }
            }
        }
        
        private void UpdateCurrentThemeStyle()
        {
            var root = rootVisualElement;
            var styleSheets = root.styleSheets;
            
            for (var i = 0; i < styleSheets.count; i++)
            {
                var styleSheet = styleSheets[i];
                
                switch (styleSheet.name)
                {
                    case "EditorPreferencesWindow Dark":
                    case "EditorPreferencesWindow Light":
                        root.styleSheets.Remove(styleSheet);
                        break;
                }
                
                root.AddStyleSheet(_isDarkTheme ? USS_DARK_PATH : USS_LIGHT_PATH);
            }
        }

        private void OnEditorUpdate()
        {
            if (_isDarkTheme != EditorGUIUtility.isProSkin)
            {
                _isDarkTheme = EditorGUIUtility.isProSkin;
                UpdateCurrentThemeStyle();
            }
        }
        
        /// <summary>
        /// Called after the GUI and all tabs have been created.
        /// </summary>
        protected abstract void OnCreateGUI(VisualElement sidebarContainer, VisualElement contentContainer);
        
        private class TabContent : ITabContent
        {
            private readonly VisualElement _content;
            
            public string DisplayName => _content?.userData as string;
            
            public TabContent(VisualElement content)
            {
                _content = content;
                _content.SetDisplay(false);
            }
            
            public void OnSelected()
            {
                _content.style.opacity = 0;
                _content.SetDisplay(true);
                
                _content.experimental.animation.Start(
                    new StyleValues { opacity = 0 },
                    new StyleValues { opacity = 1 },
                    200);
            }
            
            public void OnDeselected()
            {
                _content.SetDisplay(false);
            }
        }
    }
    
    [PublicAPI]
    public abstract class EditorPreferencesWindow<T> : EditorPreferencesWindow
        where T : EditorPreferencesWindow<T>
    {
        protected static void ShowWindow(string title)
        {
            var window = GetWindow<T>();
            
            window.minSize = new Vector2(750, 415);
            window.titleContent = new GUIContent(title ?? window.WindowData.Title, window.WindowData.Icon);
        }
        
        protected static void ShowWindow(string iconName, [CanBeNull] string title)
        {
            var window = GetWindow<T>();
            
            var icon = EditorGUIUtility.IconContent(iconName).image;
            
            window.minSize = new Vector2(750, 415);
            window.titleContent = new GUIContent(title ?? window.WindowData.Title, icon);
        }
        
        protected static void ShowWindow(Texture iconTexture, [CanBeNull] string title)
        {
            var window = GetWindow<T>();
            
            window.minSize = new Vector2(750, 415);
            window.titleContent = new GUIContent(title ?? window.WindowData.Title, iconTexture);
        }
    }
}