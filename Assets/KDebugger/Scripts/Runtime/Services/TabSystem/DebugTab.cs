using System;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.TabSystem
{
    [DisallowMultipleComponent]
    public abstract class DebugTab : DebugBehaviour
    {
        [SerializeField] protected string _title = string.Empty;
        [SerializeField] protected int _sortIndex;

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