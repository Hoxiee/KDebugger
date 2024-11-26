using System;
using System.IO;
using System.Linq;
using NiDebugger.Editor.Tools;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace NiDebugger.Editor.Dev.DependencyUpdater.Rules
{
    [Serializable]
    public class AmdefToAsmrefRule : IUpdateRule
    {
        [SerializeField] private bool _runtime;
        [SerializeField] private bool _editor;
        
        public void Execute(string relativePath)
        {
            var fullPath = Path.Combine(Application.dataPath, relativePath);
            
            foreach (var file in Directory.GetFiles(fullPath, "*.asmdef", SearchOption.AllDirectories))
            {
                try
                {
                    if (_runtime && file.EndsWith(".asmdef") && !file.EndsWith(".Editor.asmdef"))
                    {
                        File.Delete(file);
                        
                        AsmdefRefCreator.Create_Internal_Reference(relativePath);
                        
                        Debug.Log($"Replaced {file.Split('/').Last()} to {Constants.Assembly.RUNTIME + ".Ref"}");
                    }

                    if (_editor && !file.EndsWith(".asmdef") && file.EndsWith(".Editor.asmdef"))
                    {
                        File.Delete(file);
                        
                        AsmdefRefCreator.Create_InternalEditor_Reference(relativePath);
                        
                        Debug.Log($"Replaced {file.Split('/').Last()} to {Constants.Assembly.EDITOR + ".Ref"}");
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
            return null;
        }
    }
}