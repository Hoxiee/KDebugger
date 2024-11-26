using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NiDebugger.Editor.Helpers;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace NiDebugger.Editor.Dev.DependencyUpdater
{
    internal sealed class DependencyUpdaterWindow : EditorWindow
    {
        [SerializeField] private DependencyUpdaterData _dependencyUpdaterData;
        [SerializeField] private StyleSheet _styleSheet;
        
        private VisualElement _detailsSection;
        private ListView _moduleListView;
        private ScrollView _ruleScrollView;
        private VisualElement _loadingOverlay;

        private static readonly Type[] _ruleTypes = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .Where(t => typeof(IUpdateRule).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
            .ToArray();

        [MenuItem(DependencyUpdaterConstants.Window.MENU_ITEM)]
        public static void ShowWindow()
        {
            var window = GetWindow<DependencyUpdaterWindow>();
            window.titleContent = new GUIContent(DependencyUpdaterConstants.Window.NAME);
            window.minSize = new Vector2(600, 300);
        }

        private void CreateGUI()
        {
            var root = rootVisualElement;
            LoadAndApplyStyleSheet(root);
            
            var mainContainer = new TwoPaneSplitView(0, 250, TwoPaneSplitViewOrientation.Horizontal);
            mainContainer.AddToClassList("main-container");
            root.Add(mainContainer);

            CreateDependencyList(mainContainer);
            CreateDetailsSection(mainContainer);
            CreateLoadingOverlay(root);
        }

        private void LoadAndApplyStyleSheet(VisualElement root)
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
                root.styleSheets.Add(_styleSheet);
            }
        }
        
        private void CreateLoadingOverlay(VisualElement root)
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
            
            root.Add(_loadingOverlay);
        }

        private void CreateDependencyList(TwoPaneSplitView mainContainer)
        {
            var leftPane = new VisualElement();
            leftPane.AddToClassList("left-pane");
            
            var header = new Label("Dependencies");
            header.AddToClassList("section-header");
            leftPane.Add(header);

            _moduleListView = new ListView(_dependencyUpdaterData.Dependencies, 25,
                () =>
                {
                    var container = new VisualElement();
                    container.AddToClassList("dependency-list-item");
                    
                    var label = new Label();
                    label.AddToClassList("dependency-name");
                    container.Add(label);
                    
                    return container;
                },
                (element, i) =>
                {
                    var container = element;
                    var label = container.Q<Label>();
                    
                    if (i < _dependencyUpdaterData.Dependencies.Count)
                    {
                        label.text = _dependencyUpdaterData.Dependencies[i].Name;
                    }
                });

            _moduleListView.selectionChanged += OnDependencySelectionChanged;
            _moduleListView.AddToClassList("dependency-list");
            leftPane.Add(_moduleListView);

            var buttonContainer = new VisualElement();
            buttonContainer.AddToClassList("button-container");
            
            var addButton = new Button(AddNewDependency) { text = "Add" };
            var removeButton = new Button(RemoveSelectedDependency) { text = "Remove" };
            
            buttonContainer.Add(addButton);
            buttonContainer.Add(removeButton);
            
            leftPane.Add(buttonContainer);
            mainContainer.Add(leftPane);
        }

        private void CreateDetailsSection(TwoPaneSplitView mainContainer)
        {
            _detailsSection = new ScrollView(ScrollViewMode.Vertical);
            _detailsSection.AddToClassList("details-section");
            mainContainer.Add(_detailsSection);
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
                _moduleListView.Rebuild();
                SaveData();
            });
            settingsCard.Add(nameField);

            var repoUrlField = new TextField("Repository URL") { value = dependency.Repository };
            repoUrlField.RegisterValueChangedCallback(evt =>
            {
                dependency.Repository = evt.newValue;
                SaveData();
            });
            settingsCard.Add(repoUrlField);

            var localPathField = new TextField("Local Path") { value = dependency.RelativeLocalPath };
            localPathField.RegisterValueChangedCallback(evt =>
            {
                dependency.RelativeLocalPath = evt.newValue;
                SaveData();
            });
            settingsCard.Add(localPathField);
            
            var updateButton = new Button(() => _ = UpdateDependencyAsync(dependency)) { text = "Update This Dependency" };
            updateButton.AddToClassList("update-button");
            settingsCard.Add(updateButton);
        }

        private void CreateRuleGroupsSection(VisualElement container, DependencyUpdaterData.Dependency dependency)
        {
            var rulesCard = new Card("Update Rules");
            container.Add(rulesCard);

            var groupedRules = dependency.UpdateRules.GroupBy(rule => rule.GetType().Name);
            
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
                rulesCard.Add(groupCard);
            }

            var addRuleButton = new Button(() => ShowAddRuleMenu(dependency)) { text = "Add Rule" };
            addRuleButton.AddToClassList("add-rule-button");
            rulesCard.Add(addRuleButton);
        }

        private VisualElement CreateRuleContainer(DependencyUpdaterData.Dependency dependency, IUpdateRule rule)
        {
            var ruleContainer = new VisualElement();
            ruleContainer.AddToClassList("rule-container");
            
            var header = new VisualElement();
            header.AddToClassList("rule-header");
            
            var removeButton = new Button(() => RemoveRule(dependency, rule)) { text = "Remove" };
            removeButton.AddToClassList("remove-rule-button");
            
            header.Add(removeButton);
            ruleContainer.Add(header);
            
            var ruleInspector = new PropertyField(
                new SerializedObject(_dependencyUpdaterData)
                    .FindProperty("Dependencies")
                    .GetArrayElementAtIndex(_dependencyUpdaterData.Dependencies.IndexOf(dependency))
                    .FindPropertyRelative("UpdateRules")
                    .GetArrayElementAtIndex(Array.IndexOf(dependency.UpdateRules, rule)));
            
            ruleInspector.Bind(new SerializedObject(_dependencyUpdaterData));
            ruleContainer.Add(ruleInspector);
            
            return ruleContainer;
        }

        private void ShowAddRuleMenu(DependencyUpdaterData.Dependency dependency)
        {
            var menu = new GenericMenu();
            
            foreach (var ruleType in _ruleTypes)
            {
                menu.AddItem(new GUIContent(ruleType.Name.Replace("Rule", "")), false, () =>
                {
                    ArrayUtility.Add(ref dependency.UpdateRules, (IUpdateRule)Activator.CreateInstance(ruleType));
                    
                    CreateDependencyDetailsUI(dependency);
                    SaveData();
                });
            }
            
            menu.ShowAsContext();
        }

        private void RemoveRule(DependencyUpdaterData.Dependency dependency, IUpdateRule rule)
        {
            ArrayUtility.Remove(ref dependency.UpdateRules, rule);
            
            CreateDependencyDetailsUI(dependency);
            SaveData();
        }

        private void AddNewDependency()
        {
            _dependencyUpdaterData.Dependencies.Add(new DependencyUpdaterData.Dependency
            {
                Name = "New Dependency",
                UpdateRules = Array.Empty<IUpdateRule>()
            });
            
            _moduleListView.Rebuild();
            SaveData();
        }

        private void RemoveSelectedDependency()
        {
            var selectedIndex = _moduleListView.selectedIndex;
            if (selectedIndex >= 0 && selectedIndex < _dependencyUpdaterData.Dependencies.Count)
            {
                _dependencyUpdaterData.Dependencies.RemoveAt(selectedIndex);
                _moduleListView.Rebuild();
                _detailsSection.Clear();
                SaveData();
            }
        }

        private void SaveData()
        {
            AssetDatabase.SaveAssets();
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
                
                AssetDatabase.Refresh();
                AssetDatabase.SaveAssets();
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
    }
}