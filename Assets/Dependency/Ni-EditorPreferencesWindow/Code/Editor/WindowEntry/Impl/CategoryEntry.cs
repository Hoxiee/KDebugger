using System;
using System.ComponentModel;
using System.Linq;
using NiGames.Essentials;
using NiGames.Essentials.Editor;
using NiGames.Essentials.Tabs;
using UnityEngine;
using UnityEngine.UIElements;

namespace NiGames.EditorPreferencesWindow
{
    [Serializable]
    [Category("")]
    [DisplayName("Category")]
    internal class CategoryEntry : IEditorPreferencesWindowEntry
    {
        [SerializeField] protected string Title;
        [SerializeField] protected string Tooltip;
        [SerializeField] protected EditorIcon Icon;
        
        [Space]
        [SerializeField] protected bool Collapsable = true;
        [SerializeField] protected bool CollapseByDefault;
        
        [Space]
        [SerializeReference, Reference] private IEditorPreferencesContent _content;
        [SerializeReference, Reference] private IEditorPreferencesWindowEntry[] _subEntries;
        
        public VisualElement CreateButton(TabSystem tabSystem, VisualElement contentContainer)
        {
            var element = CreateCategoryButtonElement(Title, Tooltip, Icon, Collapsable, CollapseByDefault, 
                _content, contentContainer);
            
            foreach (var entry in _subEntries)
            {
                element.Content.Add(entry.CreateButton(tabSystem, contentContainer));
            }
            
            return element.Root;
        }
        
        public VisualElement CreateContent(VisualElement sidebarContainer)
        {
            var element = new VisualElement() { name = $"[Category] {Title}" };
            element.AddToClassList("epw__category-content");
            
            element.RegisterCallback<GeometryChangedEvent>(static evt =>
            {
                var elem = (VisualElement)evt.target;
                
                if (elem.childCount == 0)
                {
                    elem.style.flexGrow = 0f;
                    return;
                }
                
                elem.style.flexGrow = elem.Children().All(static t => t.style.display == DisplayStyle.Flex)
                    ? 1f
                    : 0f;
            });
            
            if (_content != null)
            {
                var content = _content.CreateGUI();
                content.name = $"[Tab] {Title}";
                content.AddToClassList("epw__tab-content");
                
                content.SetDisplay(false);
                
                element.Add(content);
            }
            
            foreach (var entry in _subEntries)
            {
                element.Add(entry.CreateContent(sidebarContainer));
            }
            
            return element;
        }
        
        public static (VisualElement Root, VisualElement Content, VisualElement TabButton) CreateCategoryButtonElement(
            string title, string tooltip, EditorIcon icon,
            bool collapsable = true, bool collapseByDefault = false, 
            IEditorPreferencesContent tabContent = null, VisualElement contentContainer = null)
        {
            var element = new VisualElement { name = $"[Category] {title}" };
            element.AddToClassList("epw__category");
            
            var tabButton = TabEntry.CreateTabButtonElement(title, tooltip, icon);
            tabButton.Root.name = $"[Tab] {title}";
            
            if (tabContent != null)
            {
                tabButton.Clickable.RegisterCallback<ClickEvent, (VisualElement Content, string Title)>(static (_, args) =>
                {
                    args.Content.Query(className: "epw__tab-content").ForEach(item =>
                    {
                        item.SetDisplay(item.name == $"[Tab] {args.Title}");
                    });
                }, (contentContainer, title));
                
                
            }
            
            var content = new VisualElement() { name = "content" };
            content.AddToClassList("epw__nested");
            
            if (collapsable)
            {
                var foldoutIcon = EditorPreferencesWindowIcons.Collapse;
                var foldout = TabEntry.AddSubButtonToTab(tabButton, "foldout", null, foldoutIcon,
                    icon1 =>
                    {
                        var isCollapsed = content.style.display != DisplayStyle.Flex;

                        content.SetDisplay(isCollapsed);
                        icon1.EnableInClassList("epw__foldout-arrow--expanded", isCollapsed);
                    },
                    icon1 =>
                    {
                        content.SetDisplay(!collapseByDefault);
                        icon1.EnableInClassList("epw__foldout-arrow--expanded", !collapseByDefault);
                    }, tabContent != null);
                
                tabButton.Root.RegisterCallback<GeometryChangedEvent>(_ =>
                {
                    if (tabContent == null && content.childCount > 0)
                    {
                        tabButton.Clickable.SetEnabled(true);
                    }
                    else if (tabContent != null || content.childCount > 0)
                    {
                        tabButton.Root.SetEnabled(true);
                    }
                    else
                    {
                        tabButton.Root.SetEnabled(false);
                    }
                    
                    foldout.SetEnabled(content.childCount > 0);
                });
            }
            
            element.Add(tabButton.Root);
            element.Add(content);
            
            return (element, content, tabButton.Root);
        }
    }
}