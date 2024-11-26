using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor;
using UnityEditor.UIElements;
using NiDebugger.Editor.Helpers;

namespace NiDebugger.Editor.Dev.DependencyUpdater
{
    [Serializable]
    public class DependencyUpdaterView : VisualElement
    {
        [SerializeField] private StyleSheet _styleSheet;
        [SerializeField] private DependencyUpdaterData _data;

        private SerializedObject _serializedObject;
        private ListView _dependencyListView;
        private VisualElement _detailsSection;
        private VisualElement _loadingOverlay;
        
        public DependencyUpdaterView(DependencyUpdaterData data)
        {
            _serializedObject = new SerializedObject(data);
            
            style.flexGrow = 1;
            
            LoadAndApplyStyleSheet();

            var splitView = new TwoPaneSplitView(0, 250, TwoPaneSplitViewOrientation.Horizontal);
            splitView.AddToClassList("main-container");
            Add(splitView);

            CreateDependencyList(splitView);
            CreateDetailsSection(splitView);
            CreateLoadingOverlay();
        }
        
        private void LoadAndApplyStyleSheet()
        {
            if (_styleSheet == null)
            {
                _styleSheet = AssetDatabase.FindAssets("DependencyUpdaterWindow t:StyleSheet")
                    .Select(AssetDatabase.GUIDToAssetPath)
                    .Select(AssetDatabase.LoadAssetAtPath<StyleSheet>)
                    .FirstOrDefault();
            }
            
            if (_styleSheet != null)
            {
                styleSheets.Add(_styleSheet);
            }
        }

        private void CreateDependencyList(TwoPaneSplitView splitView)
        {
            var leftPane = new VisualElement();
            leftPane.AddToClassList("left-pane");

            var header = new Label("Dependencies");
            header.AddToClassList("section-header");
            leftPane.Add(header);

            _dependencyListView = new ListView(_data.Dependencies, 25, MakeDependencyListItem, BindDependencyListItem);
            _dependencyListView.selectionChanged += OnDependencySelectionChanged;
            _dependencyListView.AddToClassList("dependency-list");
            leftPane.Add(_dependencyListView);

            var buttonContainer = new VisualElement();
            buttonContainer.AddToClassList("button-container");

            var addButton = new Button(AddNewDependency) { text = "" };
            addButton.AddToClassList("icon-button");
            addButton.Add(new Image { image = EditorGUIUtility.IconContent("d_Toolbar Plus").image });

            var removeButton = new Button(RemoveSelectedDependency) { text = "" };
            removeButton.AddToClassList("icon-button");
            removeButton.Add(new Image { image = EditorGUIUtility.IconContent("d_Toolbar Minus").image });

            buttonContainer.Add(addButton);
            buttonContainer.Add(removeButton);

            leftPane.Add(buttonContainer);
            splitView.Add(leftPane);
        }

        private VisualElement MakeDependencyListItem()
        {
            var container = new VisualElement();
            container.AddToClassList("dependency-list-item");

            var label = new Label();
            label.AddToClassList("dependency-name");
            container.Add(label);

            return container;
        }

        private void BindDependencyListItem(VisualElement element, int index)
        {
            var container = element;
            var label = container.Q<Label>();

            if (index < _data.Dependencies.Count)
            {
                label.text = _data.Dependencies[index].Name;
            }
        }

        private void CreateDetailsSection(TwoPaneSplitView splitView)
        {
            _detailsSection = new ScrollView(ScrollViewMode.Vertical);
            _detailsSection.AddToClassList("details-section");
            splitView.Add(_detailsSection);
        }

        private void CreateLoadingOverlay()
        {
            _loadingOverlay = new VisualElement();
            _loadingOverlay.AddToClassList("loading-overlay");
            _loadingOverlay.style.display = DisplayStyle.None;

            var spinner = new VisualElement();
            spinner.AddToClassList("spinner");

            var loadingText = new Label("Processing...");
            loadingText.AddToClassList("loading-text");

            _loadingOverlay.Add(spinner);
            _loadingOverlay.Add(loadingText);

            Add(_loadingOverlay);
        }

        private void CreateDependencyDetailsUI(DependencyUpdaterData.Dependency dependency)
        {
            _detailsSection.Clear();

            var container = new VisualElement();
            container.AddToClassList("details-container");
            _detailsSection.Add(container);

            CreateDependencySettingsSection(container, dependency);
            CreateRuleGroupsSection(container, dependency);
        }

        private void CreateDependencySettingsSection(VisualElement container, DependencyUpdaterData.Dependency dependency)
        {
            var settingsCard = new Card("Dependency Settings");
            container.Add(settingsCard);

            var nameField = new TextField("Name") { value = dependency.Name };
            
            nameField.RegisterValueChangedCallback(evt =>
            {
                dependency.Name = evt.newValue;
            });
            settingsCard.Add(nameField);

            var repoUrlField = new TextField("Repository URL") { value = dependency.Repository };
            repoUrlField.RegisterValueChangedCallback(evt =>
            {
                dependency.Repository = evt.newValue;
            });
            settingsCard.Add(repoUrlField);

            var localPathField = new TextField("Local Path") { value = dependency.RelativeLocalPath };
            localPathField.RegisterValueChangedCallback(evt =>
            {
                dependency.RelativeLocalPath = evt.newValue;
            });
            settingsCard.Add(localPathField);

            var buttonContainer = new VisualElement();
            buttonContainer.AddToClassList("button-container");

            var updateButton = new Button(() => _ = UpdateDependencyAsync(dependency)) { text = "Update This Dependency" };
            updateButton.AddToClassList("update-button");
            buttonContainer.Add(updateButton);

            var addRuleButton = new Button(() => ShowAddRuleMenu(dependency)) { text = "" };
            addRuleButton.AddToClassList("icon-button");
            addRuleButton.Add(new Image { image = EditorGUIUtility.IconContent("d_Toolbar Plus").image });
            buttonContainer.Add(addRuleButton);

            settingsCard.Add(buttonContainer);
        }

        private void CreateRuleGroupsSection(VisualElement container, DependencyUpdaterData.Dependency dependency)
        {
            var groupedRules = GroupRulesByCategory(dependency.UpdateRules);

            foreach (var group in groupedRules)
            {
                var groupCard = new Card(group.Key);
                groupCard.AddToClassList("rule-group");

                var rulesContainer = new VisualElement();
                rulesContainer.AddToClassList("rules-container");

                foreach (var rule in group)
                {
                    var ruleContainer = CreateRuleContainer(dependency, rule);
                    rulesContainer.Add(ruleContainer);
                }

                groupCard.Add(rulesContainer);
                container.Add(groupCard);
            }
        }

        private static IEnumerable<Type> GetUpdateRuleTypes()
        {
            return AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(t => typeof(IUpdateRule).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);
        }

        private void ShowAddRuleMenu(DependencyUpdaterData.Dependency dependency)
        {
            var menu = new GenericMenu();

            foreach (var ruleType in GetUpdateRuleTypes())
            {
                menu.AddItem(new GUIContent(GetRuleTypeName(ruleType)), false, () => AddRule(dependency, ruleType));
            }

            menu.ShowAsContext();
        }

        private void AddRule(DependencyUpdaterData.Dependency dependency, Type ruleType)
        {
            var newRule = (IUpdateRule)Activator.CreateInstance(ruleType);
            var newRules = dependency.UpdateRules.ToList();
            newRules.Add(newRule);
            dependency.UpdateRules = newRules.ToArray();

            CreateDependencyDetailsUI(dependency);
        }

        private IEnumerable<IGrouping<string, IUpdateRule>> GroupRulesByCategory(IUpdateRule[] rules)
        {
            return rules.GroupBy(rule => GetRuleTypeName(rule.GetType()));
        }

        private string GetRuleTypeName(Type ruleType)
        {
            return ruleType.Name.EndsWith("Rule") 
                ? ruleType.Name.Substring(0, ruleType.Name.Length - 4) 
                : ruleType.Name;
        }

        private VisualElement CreateRuleContainer(DependencyUpdaterData.Dependency dependency, IUpdateRule rule)
        {
            var ruleContainer = new VisualElement();
            ruleContainer.AddToClassList("rule-container");

            var header = new VisualElement();
            header.AddToClassList("rule-header");

            var titleLabel = new Label($"{GetRuleTypeName(rule.GetType())} - Element {Array.IndexOf(dependency.UpdateRules, rule)}");
            titleLabel.AddToClassList("rule-title");
            header.Add(titleLabel);

            var removeButton = new Button(() => RemoveRule(dependency, rule)) { text = "" };
            removeButton.AddToClassList("icon-button");
            removeButton.Add(new Image { image = EditorGUIUtility.IconContent("d_Toolbar Minus").image });
            header.Add(removeButton);

            ruleContainer.Add(header);

            var ruleInspector = new PropertyField(
                new SerializedObject(_data)
                    .FindProperty("Dependencies")
                    .GetArrayElementAtIndex(_data.Dependencies.IndexOf(dependency))
                    .FindPropertyRelative("UpdateRules")
                    .GetArrayElementAtIndex(Array.IndexOf(dependency.UpdateRules, rule)));

            ruleInspector.Bind(new SerializedObject(_data));
            ruleContainer.Add(ruleInspector);

            return ruleContainer;
        }

        private void RemoveRule(DependencyUpdaterData.Dependency dependency, IUpdateRule rule)
        {
            var newRules = dependency.UpdateRules.ToList();
            newRules.Remove(rule);
            dependency.UpdateRules = newRules.ToArray();

            CreateDependencyDetailsUI(dependency);
        }

        private void AddNewDependency()
        {
            _data.Dependencies.Add(new DependencyUpdaterData.Dependency
            {
                Name = "New Dependency",
                UpdateRules = Array.Empty<IUpdateRule>()
            });

            _dependencyListView.Rebuild();
        }

        private void RemoveSelectedDependency()
        {
            var selectedIndex = _dependencyListView.selectedIndex;
            if (selectedIndex >= 0 && selectedIndex < _data.Dependencies.Count)
            {
                _data.Dependencies.RemoveAt(selectedIndex);
                _dependencyListView.Rebuild();
                _detailsSection.Clear();
            }
        }

        private void SetProcessingState(bool isProcessing)
        {
            _loadingOverlay.style.display = isProcessing ? DisplayStyle.Flex : DisplayStyle.None;

            if (isProcessing)
            {
                EditorApplication.LockReloadAssemblies();
            }
            else
            {
                EditorApplication.UnlockReloadAssemblies();
            }
        }

        private async Task UpdateDependencyAsync(DependencyUpdaterData.Dependency dependency)
        {
            try
            {
                SetProcessingState(true);

                await GitHelper.CloneOrUpdateRepositoryAsync(dependency.Repository, dependency.RelativeLocalPath);

                foreach (var rule in dependency.UpdateRules)
                {
                    rule.Execute(dependency.RelativeLocalPath);
                }

                Debug.Log($"Successfully updated dependency: {dependency.Name}");
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to update dependency {dependency.Name}: {e.Message}");
            }
            finally
            {
                SetProcessingState(false);
            }
        }

        private void OnDependencySelectionChanged(IEnumerable<object> selectedItems)
        {
            if (selectedItems.FirstOrDefault() is DependencyUpdaterData.Dependency selectedDependency)
            {
                CreateDependencyDetailsUI(selectedDependency);
            }
            else
            {
                _detailsSection.Clear();
            }
        }

        private class Card : VisualElement
        {
            public Card(string title)
            {
                AddToClassList("card");

                var header = new Label(title);
                header.AddToClassList("card-header");
                Add(header);
            }
        }
    }
}