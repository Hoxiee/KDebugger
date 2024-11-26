using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NiDebugger.Core;
using NiDebugger.Shortcuts;
using NiGames.Essentials.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace NiDebugger.Internal.Editor.DataTypes
{
    [CustomPropertyDrawer(typeof(ServiceImpl))]
    internal sealed class ServiceImplDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var element = new VisualElement();

            var serviceField = new VisualElement()
            {
                name = "service",
                style =
                {
                    flexDirection = new StyleEnum<FlexDirection>(FlexDirection.Row),
                    flexGrow = 1,
                },
            };

            var allTypes = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(t => t.GetTypes())
                .ToArray();
            
            // ! Type
            var serviceTypes = allTypes
                .Where(t => t.IsInterface || t.IsAbstract)
                .Where(t => typeof(IDebugService).IsAssignableFrom(t))
                .Prepend(null)
                .ToArray();
            
            var serviceTypeChoices = serviceTypes.Select(t => t == null ? "None" : t.Name).ToList();

            var type = property.FindPropertyRelative("_type");
            var typeField = new DropdownField(property.displayName, serviceTypeChoices, 0)
            {
                name = "type",
                style = { flexGrow = 1, },
            };
            typeField.SetInspectorAligned(true);

            // ! Impl
            var implTypes = new Type[] { null };
            var implTypeChoices = new List<string>() { "None" };
            
            var impl = property.FindPropertyRelative("_service");
            var implField = new DropdownField(string.Empty)
            {
                name = "impl",
                style = { flexGrow = 4, },
            };
            implField.SetInspectorAligned(true);

            // ! Callbacks
            typeField.RegisterValueChangedCallback(_ =>
            {
                UpdateService();
            });
            implField.RegisterValueChangedCallback(_ =>
            {
                UpdateImpl();
            });

            UpdateService();
            UpdateImpl();

            serviceField.Add(typeField);
            serviceField.Add(implField);

            element.Add(serviceField);

            return element;

            void UpdateService()
            {
                property.serializedObject.Update();
                
                var selectedType = serviceTypes[typeField.index];
                
                implField.SetEnabled(selectedType != null);
                implField.choices.Clear();

                impl.stringValue = null;

                if (selectedType == null)
                {
                    type.stringValue = null;
                    return;
                }
                
                type.stringValue = selectedType.AssemblyQualifiedName;

                implTypes = allTypes
                    .Where(t => t != selectedType && t != typeof(IDebugService) && selectedType.IsAssignableFrom(t))
                    .Prepend(null)
                    .ToArray();
                
                implTypeChoices = implTypes.Select(t => t == null ? "None" : t.Name).ToList();
                
                implField.choices = implTypeChoices;

                implField.index = 0;

                property.serializedObject.ApplyModifiedProperties();
            }

            void UpdateImpl()
            {
                if (implField.index == -1) return;
                
                property.serializedObject.Update();
                
                var selectedType = implTypes[implField.index];
                
                if (selectedType == null)
                {
                    impl.stringValue = null;
                    return;
                }

                impl.stringValue = selectedType.AssemblyQualifiedName;
                
                property.serializedObject.ApplyModifiedProperties();
            }
        }
    }
}