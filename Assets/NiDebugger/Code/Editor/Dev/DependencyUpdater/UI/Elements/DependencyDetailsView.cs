using System;
using System.Linq;
using NiDebugger.Editor.Dev.DependencyUpdater.Rules;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace NiDebugger.Editor.Dev.DependencyUpdater
{
    internal class DependencyDetailsView : VisualElement
    {
        public event Action OnDependencyChanged;
        public event Action<DependencyUpdaterData.Dependency> OnUpdateRequested;
        
        private DependencyUpdaterData.Dependency _currentDependency;
        private SerializedObject _serializedObject;
        private VisualElement _content;

        public DependencyDetailsView()
        {
            AddToClassList("dependency-details");
            _content = new VisualElement();
            _content.AddToClassList("details-content");
            Add(_content);
        }

        public void ShowDependency(DependencyUpdaterData.Dependency dependency, DependencyUpdaterData data)
        {
            _currentDependency = dependency;
            _content.Clear();
            
            if (dependency == null) return;
            
            _serializedObject = new SerializedObject(data);
            
            var settingsCard = CreateSettingsCard(dependency);
            _content.Add(settingsCard);
            
            var rulesCard = CreateRulesCard(dependency);
            _content.Add(rulesCard);
        }

        private VisualElement CreateSettingsCard(DependencyUpdaterData.Dependency dependency)
        {
            var card = new Card("Settings");
            
            var nameField = new TextField("Name") { value = dependency.Name };
            nameField.RegisterValueChangedCallback(evt =>
            {
                dependency.Name = evt.newValue;
                OnDependencyChanged?.Invoke();
            });
            
            var repoField = new TextField("Repository") { value = dependency.Repository };
            repoField.RegisterValueChangedCallback(evt =>
            {
                dependency.Repository = evt.newValue;
                OnDependencyChanged?.Invoke();
            });
            
            var pathField = new TextField("Local Path") { value = dependency.RelativeLocalPath };
            pathField.RegisterValueChangedCallback(evt =>
            {
                dependency.RelativeLocalPath = evt.newValue;
                OnDependencyChanged?.Invoke();
            });
            
            var updateButton = new Button(() => OnUpdateRequested?.Invoke(dependency))
            {
                text = "Update",
                name = "update-dependency-button"
            };
            
            card.Add(nameField);
            card.Add(repoField);
            card.Add(pathField);
            card.Add(updateButton);
            
            return card;
        }

        private VisualElement CreateRulesCard(DependencyUpdaterData.Dependency dependency)
        {
            var card = new Card("Update Rules");
            
            var ruleGroups = dependency.UpdateRules.GroupBy(GetRuleCategory);
            foreach (var group in ruleGroups)
            {
                var groupCard = new Card(group.Key);
                groupCard.AddToClassList("rule-group");
                
                foreach (var rule in group)
                {
                    var ruleElement = CreateRuleElement(dependency, rule);
                    groupCard.Add(ruleElement);
                }
                
                card.Add(groupCard);
            }
            
            var addRuleButton = new Button(() => ShowAddRuleMenu(dependency))
            {
                text = "Add Rule",
                name = "add-rule-button"
            };
            card.Add(addRuleButton);
            
            return card;
        }

        private VisualElement CreateRuleElement(DependencyUpdaterData.Dependency dependency, IUpdateRule rule)
        {
            var element = new VisualElement();
            element.AddToClassList("rule-element");
            
            var header = new VisualElement();
            header.AddToClassList("rule-header");
            
            var removeButton = new Button(() => RemoveRule(dependency, rule)) { text = "×" };
            removeButton.AddToClassList("remove-rule-button");
            header.Add(removeButton);
            
            var content = new PropertyField(
                _serializedObject.FindProperty("Dependencies")
                    .GetArrayElementAtIndex(Array.IndexOf(_currentDependency.UpdateRules, rule)));
            
            element.Add(header);
            element.Add(content);
            
            return element;
        }
        
        private string GetRuleCategory(IUpdateRule rule)
        {
            return rule switch
            {
                NamespaceChangeRule _ => "Namespace Rules",
                _ => "Other Rules"
            };
        }
        
        private void ShowAddRuleMenu(DependencyUpdaterData.Dependency dependency)
        {
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("Namespace Change Rule"), false, () => AddRule<NamespaceChangeRule>(dependency));
            menu.ShowAsContext();
        }
        
        private void AddRule<T>(DependencyUpdaterData.Dependency dependency) where T : IUpdateRule, new()
        {
            var newRule = new T();
            var newRules = dependency.UpdateRules.ToList();
            newRules.Add(newRule);
            dependency.UpdateRules = newRules.ToArray();
            
            ShowDependency(dependency, _serializedObject.targetObject as DependencyUpdaterData);
            OnDependencyChanged?.Invoke();
        }
        
        private void RemoveRule(DependencyUpdaterData.Dependency dependency, IUpdateRule rule)
        {
            var newRules = dependency.UpdateRules.ToList();
            newRules.Remove(rule);
            dependency.UpdateRules = newRules.ToArray();
            
            ShowDependency(dependency, _serializedObject.targetObject as DependencyUpdaterData);
            OnDependencyChanged?.Invoke();
        }
    }
}