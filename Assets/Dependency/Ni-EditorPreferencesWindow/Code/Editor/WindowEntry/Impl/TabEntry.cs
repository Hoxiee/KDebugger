using System;
using System.ComponentModel;
using NiGames.Essentials;
using NiGames.Essentials.Editor;
using NiGames.Essentials.Tabs;
using UnityEngine;
using UnityEngine.UIElements;

namespace NiGames.EditorPreferencesWindow
{
    [Serializable]
    [Category("")]
    [DisplayName("Tab")]
    internal class TabEntry : IEditorPreferencesWindowEntry
    {
        [SerializeField] protected string Title;
        [SerializeField] protected string Tooltip;
        [SerializeField] protected EditorIcon Icon;
        
        [Space]
        [SerializeReference, Reference] protected IEditorPreferencesContent Content;
        
        public string DisplayName => Title;
        public string Key => $"[Tab] {Title}";
        
        public VisualElement CreateButton(TabSystem tabSystem, VisualElement contentContainer)
        {
            var (tabButton, tabClickable) = CreateTabButtonElement(Title, Tooltip, Icon, Content != null);
            tabButton.name = Key;
            
            // tabClickable.RegisterCallback<ClickEvent, (VisualElement Content, VisualElement TabButton, string Title)>(static (_, args) =>
            // {
            //     args.Content.Query(className: "epw__tab-content").ForEach(item =>
            //     {
            //         item.SetDisplay(item.name == $"[Tab] {args.Title}");
            //     });
            // }, (contentContainer, tabButton, Title));
            
            tabClickable.RegisterCallback<ClickEvent, (TabSystem TabSystem, string Key)>((_, args) =>
            {
                args.TabSystem.Select(args.Key);
            }, (tabSystem, Key));
            
            tabSystem.OnTabSelected += selected =>
            {
                tabButton.EnableInClassList("epw__tab-button--selected", selected == tabButton.name);
            };
            
            return tabButton;
        }
        
        public VisualElement CreateContent(VisualElement sidebarContainer)
        {
            var element = Content?.CreateGUI();
            
            if (element != null)
            {
                element.name = $"[Tab] {Title}";
                element.AddToClassList("epw__tab-content");
                
                element.SetDisplay(false);
            }
            
            return element;
        }

        public (VisualElement TabButton, VisualElement TabContent) CreateEntryElement(TabSystem tabSystem,
            VisualElement sidebarContainer, VisualElement contentContainer)
        {
            return default;
        }

        public static (VisualElement Root, VisualElement Clickable) CreateTabButtonElement(string title, string tooltip, EditorIcon icon, 
            bool enabled = true)
        {
            var texture = icon.GetTexture();
            
            var root = new VisualElement();
            root.AddToClassList("epw__tab");
            
            var elementIcon = new VisualElement()
            {
                name = "icon",
                style =
                {
                    backgroundImage = new StyleBackground(texture),
                }
            };
            elementIcon.AddToClassList("epw__tab-icon");
            elementIcon.SetDisplay(texture != null);
            
            var label = new Label(title)
            {
                name = "label",
            };
            label.AddToClassList("epw__tab-label");
            
            var clickable = new VisualElement() { tooltip = tooltip };
            clickable.AddToClassList("epw__tab-button");
            clickable.AddToClassList("epw__selectable");
            clickable.SetEnabled(enabled);
            
            clickable.Add(elementIcon);
            clickable.Add(label);
            
            root.Add(clickable);
            
            return (root, clickable);
        }

        public static VisualElement AddSubButtonToTab((VisualElement Root, VisualElement Clickable) tabButton,
            string name, string tooltip, EditorIcon icon,
            Action<VisualElement> onClick, Action<VisualElement> onInit = null,
            bool separateButtons = true)
        {
            var subButton = new VisualElement() { name = name, tooltip = tooltip };
            subButton.AddToClassList("epw__tab-sub-button");
            
            var subButtonIcon = new VisualElement
            {
                style =
                {
                    backgroundImage = icon.GetTexture()
                }
            };
            subButtonIcon.AddToClassList("epw__tab-sub-button-icon");
            
            onInit?.Invoke(subButtonIcon);

            if (separateButtons)
            {
                subButton.RegisterCallback<ClickEvent, (Action<VisualElement> OnClick, VisualElement Element)>(
                    static (_, args) => OnClick(args), 
                    (onClick, subButtonIcon));
                
                subButton.AddToClassList("epw__selectable");
                
                tabButton.Root.Add(subButton);
            }
            else
            {
                tabButton.Clickable.RegisterCallback<ClickEvent, (Action<VisualElement> OnClick, VisualElement Element)>(
                    static (_, args) => OnClick(args), 
                    (onClick, subButtonIcon));
                
                tabButton.Clickable.Add(subButton);
            }
            
            subButton.Add(subButtonIcon);
            
            return subButton;
            
            static void OnClick((Action<VisualElement> OnClick, VisualElement Element) args)
            {
                args.OnClick?.Invoke(args.Element);
            }
        }
    }
}