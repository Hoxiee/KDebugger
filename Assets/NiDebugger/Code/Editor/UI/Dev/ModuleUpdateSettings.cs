using System;
using System.Collections.Generic;
using UnityEngine;

namespace NiDebugger.Editor.Updation
{
    [CreateAssetMenu(menuName = "NiDebugger/ModuleUpdate Settings")]
    public class ModuleUpdateSettings : ScriptableObject
    {
        public List<Definition> modules = new List<Definition>();
        
        [Serializable]
        public class UpdateRule
        {
            public bool replaceAsmdef;
            public string newAsmdefName;
            public bool replaceNamespace;
            public string newNamespace;
            public bool changeRootFolder;
            public string newRootFolder;
            public List<string> filesToDelete = new List<string>();
        }

        [Serializable]
        public class Definition
        {
            public string moduleName;
            public string repoUrl;
            public string localPath;
            public UpdateRule updateRule = new UpdateRule();
        }
    }
}