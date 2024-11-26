using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace NiDebugger.Editor.Dev.DependencyUpdater.Rules
{
    [Serializable]
    internal class NamespaceChangeRule : IUpdateRule
    {
        [SerializeField] private string _oldNamespace;
        [SerializeField] private string _newNamespace;
        
        public void Execute(string relativePath)
        {
            var fullPath = Path.Combine(Application.dataPath, relativePath);
            
            foreach (var file in Directory.GetFiles(fullPath, "*.cs", SearchOption.AllDirectories))
            {
                try
                {
                    var content = File.ReadAllText(file);
                    var updatedContent = UpdateNamespaces(content);
                    
                    if (content != updatedContent)
                    {
                        File.WriteAllText(file, updatedContent);
                        Debug.Log($"Updated namespaces in {file}");
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"Failed to process file {file}: {e.Message}");
                }
            }
        }

        public VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var container = new VisualElement();
            
            var oldNamespaceField = new TextField("Old");
            oldNamespaceField.BindProperty(property.FindPropertyRelative("_oldNamespace"));
            
            var newNamespaceField = new TextField("New");
            newNamespaceField.BindProperty(property.FindPropertyRelative("_newNamespace"));
            
            container.Add(oldNamespaceField);
            container.Add(newNamespaceField);
            
            return container;
        }

        private string UpdateNamespaces(string content)
        {
            // Update namespace declarations
            var namespacePattern = $@"namespace\s+{_oldNamespace}([\s\n]+{{|\s*;|\s*$|\.)";
            content = Regex.Replace(content, namespacePattern, $"namespace {_newNamespace}$1");
            
            // Update using statements
            var usingPattern = $@"using\s+{_oldNamespace}([\s\n]+{{|\s*;|\s*$|\.)";
            content = Regex.Replace(content, usingPattern, $"using {_newNamespace}$1");
            
            return content;
        }
    }
}