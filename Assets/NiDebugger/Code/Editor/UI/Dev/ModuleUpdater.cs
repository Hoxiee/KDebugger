using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NiDebugger.Editor.Updation;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Debug = UnityEngine.Debug;

namespace ModuleUpdater
{
    public class ModuleUpdaterWindow : EditorWindow
    {
        private VisualElement detailsSection;
        private ListView moduleListView;
        private ModuleUpdateSettings settings;

        private void CreateGUI()
        {
            LoadSettings();

            var root = rootVisualElement;

            var splitView = new TwoPaneSplitView(0, 250, TwoPaneSplitViewOrientation.Horizontal);
            root.Add(splitView);

            var leftPane = new VisualElement();
            splitView.Add(leftPane);

            moduleListView = new ListView(settings.modules, makeItem: () => new Label(),
                bindItem: (element, i) => (element as Label).text = settings.modules[i].moduleName);
            moduleListView.selectionChanged += OnModuleSelectionChanged;
            leftPane.Add(moduleListView);

            var addModuleButton = new Button(() => AddNewModule()) { text = "Add Module" };
            leftPane.Add(addModuleButton);

            detailsSection = new VisualElement();
            splitView.Add(detailsSection);
        }

        [MenuItem("Tools/Module Updater")]
        public static void ShowWindow()
        {
            var window = GetWindow<ModuleUpdaterWindow>();
            window.titleContent = new GUIContent("Module Updater");
            window.minSize = new Vector2(450, 200);
        }

        private void LoadSettings()
        {
            settings = AssetDatabase.LoadAssetAtPath<ModuleUpdateSettings>("Assets/Editor/ModuleUpdateSettings.asset");
            if (settings == null)
            {
                settings = CreateInstance<ModuleUpdateSettings>();
                AssetDatabase.CreateAsset(settings, "Assets/Editor/ModuleUpdateSettings.asset");
                AssetDatabase.SaveAssets();
            }
        }

        private void AddNewModule()
        {
            settings.modules.Add(new ModuleUpdateSettings.Definition { moduleName = "New Module" });
            moduleListView.Rebuild();
            AssetDatabase.SaveAssets();
        }

        private void OnModuleSelectionChanged(IEnumerable<object> selectedItems)
        {
            detailsSection.Clear();
            if (selectedItems.Any())
            {
                var selectedModule = selectedItems.First() as ModuleUpdateSettings.Definition;
                CreateModuleDetailsUI(selectedModule);
            }
        }

        private void CreateModuleDetailsUI(ModuleUpdateSettings.Definition module)
        {
            var nameField = new TextField("Module Name") { value = module.moduleName };
            nameField.RegisterValueChangedCallback(evt =>
            {
                module.moduleName = evt.newValue;
                moduleListView.Rebuild();
                AssetDatabase.SaveAssets();
            });
            detailsSection.Add(nameField);

            var repoUrlField = new TextField("Repository URL") { value = module.repoUrl };
            repoUrlField.RegisterValueChangedCallback(evt =>
            {
                module.repoUrl = evt.newValue;
                AssetDatabase.SaveAssets();
            });
            detailsSection.Add(repoUrlField);

            var localPathField = new TextField("Local Path") { value = module.localPath };
            localPathField.RegisterValueChangedCallback(evt =>
            {
                module.localPath = evt.newValue;
                AssetDatabase.SaveAssets();
            });
            detailsSection.Add(localPathField);

            var rule = module.updateRule;

            var replaceAsmdefToggle = new Toggle("Replace Asmdef") { value = rule.replaceAsmdef };
            replaceAsmdefToggle.RegisterValueChangedCallback(evt =>
            {
                rule.replaceAsmdef = evt.newValue;
                AssetDatabase.SaveAssets();
            });
            detailsSection.Add(replaceAsmdefToggle);

            var newAsmdefNameField = new TextField("New Asmdef Name") { value = rule.newAsmdefName };
            newAsmdefNameField.RegisterValueChangedCallback(evt =>
            {
                rule.newAsmdefName = evt.newValue;
                AssetDatabase.SaveAssets();
            });
            detailsSection.Add(newAsmdefNameField);

            var replaceNamespaceToggle = new Toggle("Replace Namespace") { value = rule.replaceNamespace };
            replaceNamespaceToggle.RegisterValueChangedCallback(evt =>
            {
                rule.replaceNamespace = evt.newValue;
                AssetDatabase.SaveAssets();
            });
            detailsSection.Add(replaceNamespaceToggle);

            var newNamespaceField = new TextField("New Namespace") { value = rule.newNamespace };
            newNamespaceField.RegisterValueChangedCallback(evt =>
            {
                rule.newNamespace = evt.newValue;
                AssetDatabase.SaveAssets();
            });
            detailsSection.Add(newNamespaceField);

            var changeRootFolderToggle = new Toggle("Change Root Folder") { value = rule.changeRootFolder };
            changeRootFolderToggle.RegisterValueChangedCallback(evt =>
            {
                rule.changeRootFolder = evt.newValue;
                AssetDatabase.SaveAssets();
            });
            detailsSection.Add(changeRootFolderToggle);

            var newRootFolderField = new TextField("New Root Folder") { value = rule.newRootFolder };
            newRootFolderField.RegisterValueChangedCallback(evt =>
            {
                rule.newRootFolder = evt.newValue;
                AssetDatabase.SaveAssets();
            });
            detailsSection.Add(newRootFolderField);

            var filesToDeleteField = new TextField("Files to Delete (comma-separated)")
                { value = string.Join(",", rule.filesToDelete) };
            filesToDeleteField.RegisterValueChangedCallback(evt =>
            {
                rule.filesToDelete = evt.newValue.Split(',').Select(s => s.Trim()).ToList();
                AssetDatabase.SaveAssets();
            });
            detailsSection.Add(filesToDeleteField);

            var updateButton = new Button(() => UpdateModule(module)) { text = "Update Module" };
            detailsSection.Add(updateButton);
        }

        private void UpdateModule(ModuleUpdateSettings.Definition module)
        {
            try
            {
                CloneOrPullRepo(module);
                ApplyUpdateRules(module);
                AssetDatabase.Refresh();
                EditorUtility.DisplayDialog("Success", $"{module.moduleName} has been updated successfully!", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError($"Error updating {module.moduleName}: {e.Message}");
                EditorUtility.DisplayDialog("Error", $"Failed to update {module.moduleName}: {e.Message}", "OK");
            }
        }

        private void CloneOrPullRepo(ModuleUpdateSettings.Definition module)
        {
            var fullPath = Path.GetFullPath(module.localPath);
            if (Directory.Exists(fullPath))
                ExecuteGitCommand(fullPath, "pull");
            else
                ExecuteGitCommand(Path.GetDirectoryName(fullPath),
                    $"clone {module.repoUrl} {Path.GetFileName(fullPath)}");
        }

        private void ApplyUpdateRules(ModuleUpdateSettings.Definition module)
        {
            var rule = module.updateRule;
            var fullPath = Path.GetFullPath(module.localPath);

            if (rule.replaceAsmdef) ReplaceAsmdef(fullPath, rule.newAsmdefName);

            if (rule.replaceNamespace) ReplaceNamespace(fullPath, rule.newNamespace);

            if (rule.changeRootFolder) ChangeRootFolder(fullPath, rule.newRootFolder);

            foreach (var fileToDelete in rule.filesToDelete) DeleteFile(Path.Combine(fullPath, fileToDelete));
        }

        private void ReplaceAsmdef(string rootPath, string newName)
        {
            var asmdefFiles = Directory.GetFiles(rootPath, "*.asmdef", SearchOption.AllDirectories);
            foreach (var file in asmdefFiles)
            {
                var content = File.ReadAllText(file);
                content = content.Replace("\"name\": \"" + Path.GetFileNameWithoutExtension(file) + "\"",
                    "\"name\": \"" + newName + "\"");
                File.WriteAllText(file, content);
                File.Move(file, Path.Combine(Path.GetDirectoryName(file), newName + ".asmdef"));
            }
        }

        private void ReplaceNamespace(string rootPath, string newNamespace)
        {
            var csFiles = Directory.GetFiles(rootPath, "*.cs", SearchOption.AllDirectories);
            foreach (var file in csFiles)
            {
                var content = File.ReadAllText(file);
                content = Regex.Replace(content, @"namespace\s+[\w.]+",
                    "namespace " + newNamespace);
                File.WriteAllText(file, content);
            }
        }

        private void ChangeRootFolder(string currentPath, string newRootFolder)
        {
            var parentDir = Path.GetDirectoryName(currentPath);
            var newPath = Path.Combine(parentDir, newRootFolder);
            Directory.Move(currentPath, newPath);
        }

        private void DeleteFile(string filePath)
        {
            if (File.Exists(filePath)) File.Delete(filePath);
        }

        private void ExecuteGitCommand(string workingDir, string arguments)
        {
            var processInfo = new ProcessStartInfo("git", arguments)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                WorkingDirectory = workingDir
            };

            using var process = Process.Start(processInfo);
            
            process!.WaitForExit();
            if (process.ExitCode != 0)
            {
                throw new Exception($"Git command failed: {process.StandardError.ReadToEnd()}");
            }
        }
    }
}