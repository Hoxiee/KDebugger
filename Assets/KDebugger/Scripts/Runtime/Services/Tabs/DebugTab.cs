using System;
using KDebugger.Plugins.TriInspector;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Tabs
{
    [DisallowMultipleComponent]
    public abstract class DebugTab : DebugBehaviour, IDisposable
    {
        [SerializeField] private bool _createButton;
        
        [ShowIf(nameof(_createButton))]
        [SerializeField] private Sprite _buttonIcon;
        
        [Space]
        [SerializeField] protected string _title = string.Empty;
        [SerializeField] protected int _sortIndex;
        
        public TabButton AttachedButton { get; private set; }
        
        public Sprite ButtonIcon => _buttonIcon;
        public bool CreateButton => _createButton;
        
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
        
        public abstract void Setup(TabController controller);
        public abstract void Dispose();
        
        internal virtual void OnTabEnter()
        {
        }
        
        internal virtual void OnTabExit()
        {
        }
    }
}