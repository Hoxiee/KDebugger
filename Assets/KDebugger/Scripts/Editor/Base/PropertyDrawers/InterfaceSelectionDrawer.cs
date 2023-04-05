using System;
using System.Collections.Generic;
using KDebugger.Core.Attributes;
using UnityEditor;
using UnityEngine;

namespace KDebugger.Editor.Base.PropertyDrawers
{
    [CustomPropertyDrawer(typeof(InterfaceSelectionAttribute))]
    public class InterfaceSelectionDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);
            
            var interfaceSelectionAttribute = (InterfaceSelectionAttribute) attribute;
            
            if (property.propertyType == SerializedPropertyType.String)
            {
                var types = interfaceSelectionAttribute.InterfaceType.Assembly.GetTypes();
                
                if (interfaceSelectionAttribute.InterfaceType != null)
                {
                    var options = new List<string>();
                    
                    foreach (var type in types)
                    {
                        if (type.GetInterface(interfaceSelectionAttribute.InterfaceType.Name) != null)
                        {
                            if (interfaceSelectionAttribute.OnlyIfDefaultConstructor)
                            {
                                if (type.GetConstructor(Type.EmptyTypes) != null)
                                {
                                    options.Add(type.Name);
                                }
                            }
                            else
                            {
                                options.Add(type.Name);
                            }
                        }
                    }
                    
                    var selectedIndex = options.IndexOf(property.stringValue);
                    
                    selectedIndex = EditorGUI.Popup(position, label.text, selectedIndex, options.ToArray());
                    
                    if (selectedIndex >= 0 && selectedIndex < options.Count)
                    {
                        property.stringValue = options[selectedIndex];
                    }
                    else
                    {
                        property.stringValue = string.Empty;
                    }
                }
            }
            else
            {
                EditorGUI.LabelField(position, label.text, "Attribute only applies to fields of type string.");
            }
            
            EditorGUI.EndProperty();
        }
    }
}