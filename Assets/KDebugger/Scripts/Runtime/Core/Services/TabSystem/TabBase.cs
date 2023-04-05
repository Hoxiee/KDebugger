using KDebugger.Workflow;
using NaughtyAttributes;
using UnityEngine;

namespace KDebugger.Core.Services.TabSystem
{
    [DisallowMultipleComponent]
    public abstract class TabBase : DebugBehaviour
    {
        [Foldout("Tab Config")]
        [SerializeField] protected string _title = string.Empty;
        
        [Foldout("Tab Config")]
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