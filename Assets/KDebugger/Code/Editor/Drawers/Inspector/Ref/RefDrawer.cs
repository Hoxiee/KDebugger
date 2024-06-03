#if UNITY_2019_3_OR_NEWER
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using KDebugger.Core;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace KDebugger.Editor.Drawers
{
    [CustomPropertyDrawer(typeof(RefAttribute))]
    public class RefDrawer : PropertyDrawer
    {
        struct TypePopupCache
        {
            public AdvancedTypePopup TypePopup { get; }
            public AdvancedDropdownState State { get; }

            public TypePopupCache(AdvancedTypePopup typePopup, AdvancedDropdownState state)
            {
                TypePopup = typePopup;
                State = state;
            }
        }

        const int k_MaxTypePopupLineCount = 13;
        static readonly Type k_UnityObjectType = typeof(UnityEngine.Object);
        static readonly GUIContent k_NullDisplayName = new GUIContent(TypeMenuUtility.k_NullDisplayName);
        static readonly GUIContent k_IsNotManagedReferenceLabel = new GUIContent("The property type is not manage reference.");

        readonly Dictionary<string, TypePopupCache> m_TypePopups = new Dictionary<string, TypePopupCache>();
        readonly Dictionary<string, GUIContent> m_TypeNameCaches = new Dictionary<string, GUIContent>();

        SerializedProperty m_TargetProperty;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            if (property.propertyType == SerializedPropertyType.ManagedReference)
            {
                // Draw the subclass selector popup.
                var popupPosition = new Rect(position);
                popupPosition.width -= EditorGUIUtility.labelWidth;
                popupPosition.x += EditorGUIUtility.labelWidth;
                popupPosition.height = EditorGUIUtility.singleLineHeight;

                if (EditorGUI.DropdownButton(popupPosition, GetTypeName(property), FocusType.Keyboard))
                {
                    var popup = GetTypePopup(property);
                    m_TargetProperty = property;
                    popup.TypePopup.Show(popupPosition);
                }

                // Check if a custom property drawer exists for this type.
                var customDrawer = GetCustomPropertyDrawer(property);
                if (customDrawer != null)
                {
                    // Draw the property with custom property drawer.
                    var foldoutRect = new Rect(position);
                    foldoutRect.height = EditorGUIUtility.singleLineHeight;
                    property.isExpanded = EditorGUI.Foldout(foldoutRect, property.isExpanded, label, true);

                    if (property.isExpanded)
                    {
                        using (new EditorGUI.IndentLevelScope())
                        {
                            var indentedRect = position;
                            var foldoutDifference = EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
                            indentedRect.height = customDrawer.GetPropertyHeight(property, label);
                            indentedRect.y += foldoutDifference;
                            customDrawer.OnGUI(indentedRect, property, label);
                        }
                    }
                }
                else
                {
                    EditorGUI.PropertyField(position, property, label, true);
                }
            }
            else
            {
                EditorGUI.LabelField(position, label, k_IsNotManagedReferenceLabel);
            }

            EditorGUI.EndProperty();
        }

        PropertyDrawer GetCustomPropertyDrawer(SerializedProperty property)
        {
            var propertyType = ManagedReferenceUtility.GetType(property.managedReferenceFullTypename);
            if (propertyType != null && PropertyDrawerCache.TryGetPropertyDrawer(propertyType, out var drawer))
            {
                return drawer;
            }

            return null;
        }

        TypePopupCache GetTypePopup(SerializedProperty property)
        {
            // Cache this string. This property internally call Assembly.GetName, which result in a large allocation.
            var managedReferenceFieldTypename = property.managedReferenceFieldTypename;

            if (!m_TypePopups.TryGetValue(managedReferenceFieldTypename, out var result))
            {
                var state = new AdvancedDropdownState();

                var baseType = ManagedReferenceUtility.GetType(managedReferenceFieldTypename);
                var popup = new AdvancedTypePopup(
                    TypeCache.GetTypesDerivedFrom(baseType).Append(baseType).Where(p =>
                        (p.IsPublic || p.IsNested) &&
                        !p.IsAbstract &&
                        !p.IsGenericType &&
                        p.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                            .Any(t => !t.GetParameters().Any()) &&
                        !k_UnityObjectType.IsAssignableFrom(p) 
                    ),
                    k_MaxTypePopupLineCount,
                    state
                );
                popup.OnItemSelected += item =>
                {
                    var type = item.Type;

                    // Apply changes to individual serialized objects.
                    foreach (var targetObject in m_TargetProperty.serializedObject.targetObjects)
                    {
                        var individualObject = new SerializedObject(targetObject);
                        var individualProperty = individualObject.FindProperty(m_TargetProperty.propertyPath);

                        var obj = individualProperty.SetManagedReference(type);
                        individualProperty.isExpanded = (obj != null);

                        individualObject.ApplyModifiedProperties();
                        individualObject.Update();
                    }
                };

                result = new TypePopupCache(popup, state);
                m_TypePopups.Add(managedReferenceFieldTypename, result);
            }

            return result;
        }

        GUIContent GetTypeName(SerializedProperty property)
        {
            // Cache this string.
            var managedReferenceFullTypename = property.managedReferenceFullTypename;

            if (string.IsNullOrEmpty(managedReferenceFullTypename))
            {
                return k_NullDisplayName;
            }

            if (m_TypeNameCaches.TryGetValue(managedReferenceFullTypename, out var cachedTypeName))
            {
                return cachedTypeName;
            }

            var type = ManagedReferenceUtility.GetType(managedReferenceFullTypename);
            string typeName = null;
            
            var typeMenu = TypeMenuUtility.GetAttribute(type);
            if (typeMenu != null)
            {
                typeName = typeMenu.GetTypeNameWithoutPath();
                if (!string.IsNullOrWhiteSpace(typeName))
                {
                    typeName = ObjectNames.NicifyVariableName(typeName);
                }
            }

            if (string.IsNullOrWhiteSpace(typeName))
            {
                typeName = ObjectNames.NicifyVariableName(type.Name);
            }

            var displayNameAttr = type.GetCustomAttribute<DisplayNameAttribute>();
            if (displayNameAttr != null && !string.IsNullOrWhiteSpace(displayNameAttr.DisplayName))
            {
                typeName = ObjectNames.NicifyVariableName(displayNameAttr.DisplayName);
            }

            var result = new GUIContent(typeName);
            m_TypeNameCaches.Add(managedReferenceFullTypename, result);
            return result;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var customDrawer = GetCustomPropertyDrawer(property);
            if (customDrawer != null)
            {
                return property.isExpanded
                    ? EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing +
                      customDrawer.GetPropertyHeight(property, label)
                    : EditorGUIUtility.singleLineHeight;
            }
            else
            {
                return property.isExpanded ? EditorGUI.GetPropertyHeight(property, true) : EditorGUIUtility.singleLineHeight;
            }
        }
    }
}
#endif