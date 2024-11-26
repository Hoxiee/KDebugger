using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace NiDebugger.Editor.Dev.DependencyUpdater
{
    internal class DependencyListView : VisualElement
    {
        public event Action<DependencyUpdaterData.Dependency> OnDependencySelected;
        public event Action OnDependencyAdded;
        public event Action OnDependencyRemoved;
        
        private readonly ListView _listView;
        private readonly DependencyUpdaterData _data;

        public DependencyListView(DependencyUpdaterData data)
        {
            _data = data;
            AddToClassList("dependency-list-container");
            
            var header = new Label("Dependencies") { name = "dependency-list-header" };
            Add(header);
            
            _listView = new ListView(data.Dependencies, 24, MakeListItem, BindListItem);
            _listView.AddToClassList("dependency-list");
            _listView.selectionChanged += OnSelectionChanged;
            Add(_listView);
            
            var buttonContainer = CreateButtonContainer();
            Add(buttonContainer);
        }

        private VisualElement MakeListItem()
        {
            var element = new VisualElement();
            element.AddToClassList("dependency-list-item");
            
            var nameLabel = new Label();
            nameLabel.AddToClassList("dependency-name");
            element.Add(nameLabel);
            
            return element;
        }

        private void BindListItem(VisualElement element, int index)
        {
            var nameLabel = element.Q<Label>();
            
            if (index < _data.Dependencies.Count)
            {
                nameLabel.text = _data.Dependencies[index].Name;
            }
        }

        private VisualElement CreateButtonContainer()
        {
            var container = new VisualElement();
            container.AddToClassList("list-button-container");
            
            var addButton = new Button(AddNewDependency) { text = "+" };
            var removeButton = new Button(RemoveSelectedDependency) { text = "-" };
            
            container.Add(addButton);
            container.Add(removeButton);
            
            return container;
        }

        private void OnSelectionChanged(IEnumerable<object> selectedItems)
        {
            var dependency = selectedItems.FirstOrDefault() as DependencyUpdaterData.Dependency;
            OnDependencySelected?.Invoke(dependency);
        }

        private void AddNewDependency()
        {
            _data.Dependencies.Add(new DependencyUpdaterData.Dependency
            {
                Name = "New Dependency",
                UpdateRules = Array.Empty<IUpdateRule>()
            });
            
            _listView.Rebuild();
            OnDependencyAdded?.Invoke();
        }

        private void RemoveSelectedDependency()
        {
            var selectedIndex = _listView.selectedIndex;
            if (selectedIndex >= 0 && selectedIndex < _data.Dependencies.Count)
            {
                _data.Dependencies.RemoveAt(selectedIndex);
                _listView.Rebuild();
                OnDependencyRemoved?.Invoke();
            }
        }
    }
}