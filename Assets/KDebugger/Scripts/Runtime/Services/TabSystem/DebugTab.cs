using System;
using KDebugger.Plugins.TriInspector.Attributes;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.TabSystem
{
    [DeclareFoldoutGroup("Setup", Expanded = false)]
    [DeclareBoxGroup("Config", HideTitle = false)]
    [DisallowMultipleComponent]
    public abstract class DebugTab : DebugBehaviour
    {
        [Group("Setup")]
        [SerializeField] protected string _title = string.Empty;
        
        [Group("Setup")]
        [SerializeField] protected int _sortIndex;
        
        [GroupNext("Config")]
        [SerializeField, ReadOnly] protected __ _;
        
        [Serializable]
        protected struct __
        {
        }
        
        public int SortIndex
        {
            get => _sortIndex;
            protected set => _sortIndex = value;
        }
        
        public string Title
        {
            get => _title;
            protected set => _title = value;
        }
        
        internal abstract void Setup(TabController controller);
        internal abstract void Dispose();
        
        internal virtual void OnTabEnter()
        {
        }
        
        internal virtual void OnTabExit()
        {
        }
    }
}