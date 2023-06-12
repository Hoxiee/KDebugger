using System;
using KDebugger.Plugins.TriInspector;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Tabs
{
    [DeclareFoldoutGroup("Tab Setup")]
    [DisallowMultipleComponent]
    public abstract class DebugTab : DebugBehaviour, IDisposable
    {
        [GroupNext("Tab Setup")]
        [SerializeField] private bool _createButton = true;
        
        [ShowIf(nameof(_createButton), true)]
        [SerializeField] private Sprite _buttonIcon;
        
        [ShowIf(nameof(_createButton), false)]
        [SerializeField] private TabButton _buttonToAttach;
        
        [Space]
        [SerializeField] protected string _title = string.Empty;
        [SerializeField] protected int _sortIndex;
        
        public TabButton AttachedButton { get; private set; }
        
        public bool CreateButton => _createButton;
        public Sprite ButtonIcon => _buttonIcon;
        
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

        protected override void Awaked()
        {
            gameObject.SetActive(false);
        }

        public void Setup(TabController controller, TabButton tabButton = null, DebugTabSettings settings = null)
        {
            if (_createButton)
            {
                AttachedButton = Instantiate(controller.TabButtonPrefab, controller.TabButtonsContainer, false);
            }
            else
            {
                AttachedButton = tabButton ? tabButton : _buttonToAttach;
            }
            
            AttachedButton.Setup(controller, this);
            
            if (this is IDebugTabSettings tabSettings && settings != null)
            {
                tabSettings.Settings = settings;
            }
            
            OnSetup(controller);
        }
        
        public void Dispose()
        {
            if (_createButton)
            {
                Destroy(AttachedButton.gameObject);
            }
            else
            {
                AttachedButton.gameObject.SetActive(false);
            }
            
            AttachedButton = null;

            OnDispose();
        }
        
        protected abstract void OnSetup(TabController controller);
        protected abstract void OnDispose();
        
        internal virtual void OnTabEnter()
        {
        }
        
        internal virtual void OnTabExit()
        {
        }
        
        internal virtual void OnTabReload()
        {
        }
    }
    
    [Serializable]
    public sealed class DebugTabDefinition
    {
        [Group("Tab")]
        [OnValueChanged("OnTabChanged")]
        [SerializeField] private DebugTab _tab;
        
        [ShowIf("TabIsNotNull")]
        [HideLabel, LabelText("Settings")]
        [SerializeReference, HideReferencePicker] private DebugTabSettings _tabSettings;
        
        public DebugTab Tab => _tab;
        public DebugTabSettings TabSettings => _tabSettings;
        
#if UNITY_EDITOR
        private bool TabIsNotNull => _tab != null;
        
        private void OnTabChanged()
        {
            _tabSettings = _tab != null && _tab is IDebugTabSettings tabSettings ? tabSettings.Settings : null;
        }
#endif
    }
}