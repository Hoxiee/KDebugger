using System.Linq;
using NiDebugger.Commands;
using NiDebugger.Shortcuts;
using NiGames.Essentials.Editor;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace NiDebugger.Editor.Elements
{
    internal sealed class ShortcutElement : BaseField<Shortcut>
    {
        private const string USS_PATH = "ShortcutElement.uss";
        private const string UXML_PATH = "ShortcutElement.uxml";

        private ICommands _commands;
        
        private readonly Button _alt;
        private readonly Button _ctrl;
        private readonly Button _shift;
        private readonly EnumField _key;
        private readonly DropdownField _action;

        public ShortcutElement(ICommands commands, string label = null) : this(label)
        {
            _commands = commands;
        }
        
        public ShortcutElement() : this(string.Empty)
        {
        }
        
        public ShortcutElement(string label) : base(label, VisualElementUtility.GetUxml(UXML_PATH))
        {
            this.AddStyleSheet(USS_PATH);
            this.SetInspectorAligned(true);
            
            _alt = this.Q<Button>("alt");
            _ctrl = this.Q<Button>("ctrl");
            _shift = this.Q<Button>("shift");
            
            _key = this.Q<EnumField>("key");
            _action = this.Q<DropdownField>("action");
        }
        
        public void Construct(SerializedProperty property, ICommands commands)
        {
            if (_commands != null) return;
            
            _commands = commands;
            
            this.Unbind();
            this.BindProperty(property);
        }
        
#if UNITY_2023_2_OR_NEWER
        protected override void HandleEventBubbleUp(EventBase evt)
#else
        protected override void ExecuteDefaultActionAtTarget(EventBase evt)
#endif
        {
            if (BindingUtility.TryGetPropertyBindEvent(evt, out var property))
            {
                if (property is { propertyType: SerializedPropertyType.Generic, boxedValue: Shortcut shortcut })
                {
                    var choices = _commands
                        .GetCommands()
                        .ToDictionary(k => k.Name, v => v.Alias);
                    
                    _action.choices = choices.Keys.ToList();
                    
                    _alt.clicked += () => SetModifierState(property, ref shortcut, _alt, KeyModifier.Alt);
                    _ctrl.clicked += () => SetModifierState(property, ref shortcut, _ctrl, KeyModifier.Ctrl);
                    _shift.clicked += () => SetModifierState(property, ref shortcut, _shift, KeyModifier.Shift);

                    _key.BindProperty(property.FindPropertyRelative("Key"));
                    
                    _key.RegisterValueChangedCallback(e =>
                    {
                        shortcut.Key = (KeyCode)e.newValue;
                        ApplyValue(property, shortcut);
                    });
                    
                    _action.RegisterValueChangedCallback(e =>
                    {
                        shortcut.Action = choices[e.newValue];
                        ApplyValue(property, shortcut);
                    });
                    
                    SetModifierSelected(_alt, shortcut.Alt);
                    SetModifierSelected(_ctrl, shortcut.Ctrl);
                    SetModifierSelected(_shift, shortcut.Shift);
                    
                    _key.SetValueWithoutNotify(shortcut.Key);
                    _action.SetValueWithoutNotify(choices.FirstOrDefault(t => t.Value == shortcut.Action).Key);
                }
                
                evt.StopPropagation();
#if !UNITY_2023_2_OR_NEWER
                evt.PreventDefault();
#endif
                
                return;
            }
            
            return;
            
            static void ApplyValue(SerializedProperty property, Shortcut shortcut)
            {
                property.serializedObject.Update();
                property.boxedValue = shortcut;
                property.serializedObject.ApplyModifiedProperties();
            }
            
            static void SetModifierState(SerializedProperty property, ref Shortcut shortcut, Button btn, KeyModifier modifier)
            {
                shortcut.Modifiers = (shortcut.Modifiers & modifier) != 0
                    ? shortcut.Modifiers & ~modifier
                    : shortcut.Modifiers ^ modifier;
                
                SetModifierSelected(btn, (shortcut.Modifiers & modifier) != 0);
                
                ApplyValue(property, shortcut);
            }
            
            static void SetModifierSelected(Button btn, bool enable)
            {
                btn.EnableInClassList("button--selected", enable);
            }
        }
        
        private new class UxmlFactory : UxmlFactory<ShortcutElement, UxmlTraits> { }
        private new class UxmlTraits : BaseField<Shortcut>.UxmlTraits
        {
            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
            }
        }
    }
}