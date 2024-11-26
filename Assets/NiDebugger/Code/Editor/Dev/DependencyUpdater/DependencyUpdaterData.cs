using System;
using System.Collections.Generic;
using UnityEngine;

namespace NiDebugger.Editor.Dev.DependencyUpdater
{
#if NI_DEBUGGER_DEV
    [CreateAssetMenu(
        menuName = DependencyUpdaterConstants.Menu.ROOT + "DependencyUpdater Data", 
        fileName = "DependencyUpdater Data", 
        order = DependencyUpdaterConstants.Menu.ITEM_ORDER)]
#endif
    [Serializable]
    public sealed class DependencyUpdaterData : ScriptableObject
    {
        public List<Dependency> Dependencies = new();
        
        [Serializable]
        public class Dependency
        {
            public string Name;
            public string Repository;
            public string RelativeLocalPath;
            [SerializeReference] public IUpdateRule[] UpdateRules;
        }
    }
}