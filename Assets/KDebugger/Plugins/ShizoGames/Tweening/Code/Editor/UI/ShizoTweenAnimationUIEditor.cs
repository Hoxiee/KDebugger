using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShizoGames.Tweening.UI
{
    [CustomEditor(typeof(ShizoTweenAnimationUI))]
    public sealed class ShizoTweenAnimationUIEditor : Editor
    {
        [SerializeField] private VisualTreeAsset _visualTree;
        
        [SerializeField] private StyleSheet _styleSheet;
        
        [SerializeField] private VisualTreeAsset _sequenceItemTemplate;
        
        public override VisualElement CreateInspectorGUI()
        {
            #region Root
            
            var root = new VisualElement
            {
                style =
                {
                    flexGrow = 1f
                }
            };
            
            _visualTree.CloneTree(root);
            
            root.styleSheets.Add(_styleSheet);
            
            #endregion
            
            var controlContainer = root.Q("control-container");
            var mainContainer = root.Q("main-container");
            
            // Control Container
            {
                
            }
            
            // Main Container
            {
                var sequenceList = mainContainer.Q<ListView>("sequence-list");

                var sequenceTypeDict = TypeCache.GetTypesDerivedFrom<ShizoTweenAnimationUI.SequenceItem>()
                    .Where(t =>
                        !t.IsAbstract &&
                        !t.IsGenericType &&
                        !typeof(UnityEngine.Object).IsAssignableFrom(t) &&
                        t.GetCustomAttribute<SerializableAttribute>() != null &&
                        t.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Any(
                            c => !c.GetParameters().Any()))
                    .ToDictionary(k => 
                        {
                            var attr = k.GetCustomAttribute<DisplayNameAttribute>();

                            var value = attr != null && !string.IsNullOrWhiteSpace(attr.DisplayName)
                                ? attr.DisplayName
                                : k.Name;

                            return value;
                        },
                        v => v)
                    .OrderBy(t => t.Key)
                    .ToDictionary(k => k.Key, v => v.Value);
                
                sequenceList.makeItem += () => _sequenceItemTemplate.CloneTree().contentContainer;
                sequenceList.bindItem += (element, i) =>
                {
                    var dropdown = element.Q<DropdownField>();
                    
                    dropdown.choices = sequenceTypeDict.Keys.ToList();
                    
                    var prop = serializedObject.FindProperty(sequenceList.bindingPath).GetArrayElementAtIndex(i);
                    
                    dropdown.bindingPath = prop.propertyPath;
                    
                    dropdown.RegisterValueChangedCallback(evt =>
                    {
                        if (evt.newValue == evt.previousValue) return;
                        
                        prop.managedReferenceValue = Activator.CreateInstance(sequenceTypeDict[evt.newValue]);
                        
                        // sequenceTypeDict[evt.newValue].GetCustomAttribute<CustomPropertyDrawer>()
                        
                        serializedObject.ApplyModifiedProperties();
                    });
                    
                    dropdown.value = prop.managedReferenceValue == null
                        ? sequenceTypeDict.Keys.FirstOrDefault()
                        : sequenceTypeDict.First(t => prop.managedReferenceValue.GetType() == t.Value).Key;
                };
            }
            
            return root;
        }
    }
}