using System;
using JetBrains.Annotations;
using KDebugger.Plugins.TriInspector;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Tabs
{
    [DisallowMultipleComponent]
    public abstract class DebugTab : DebugBehaviour
    {
        public bool IsSetup { get; private set; }
        public bool InvokeTabEnterOnStarted { get; private set; }
        
        [GroupNext("Tab Setup")]
        [SerializeField] private bool _createButton = true;
        
        [ShowIf(nameof(_createButton), true)]
        [SerializeField] private Sprite _buttonIcon;
        
        [ShowIf(nameof(_createButton), false)]
        [SerializeField] private TabButton _buttonToAttach;
        
        [Space]
        [SerializeField] protected string _title = string.Empty;

        private TabController _controller;
        
        public TabButton AttachedButton { get; private set; }
        
        public bool CreateButton => _createButton;
        public Sprite ButtonIcon => _buttonIcon;
        
        public string Title
        {
            get => _title;
            protected set => _title = value;
        }

        protected override void Awaked()
        {
            gameObject.SetActive(false);
        }

        protected override void Started()
        {
            if (IsSetup || _controller == null) return;
            
            OnSetup();

            if (InvokeTabEnterOnStarted)
            {
                OnTabEnter();

                InvokeTabEnterOnStarted = false;
            }
            
            IsSetup = true;
        }

        internal void Setup(TabController controller, TabButton tabButton = null, DebugTabSettings settings = null)
        {
            if (IsSetup) return;
            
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
            
            OnPreSetup(controller);
            
            _controller = controller;
        }
        
        internal void Dispose()
        {
            if (!IsSetup) return;
            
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

            IsSetup = false;
        }

        internal void OnTabEnterDelayed()
        {
            if (IsSetup) return;
            
            InvokeTabEnterOnStarted = true;
        }

        protected abstract void OnPreSetup(TabController controller);
        protected abstract void OnSetup();
        protected abstract void OnDispose();
        
        internal abstract void OnTabEnter();
        internal abstract void OnTabExit();
        internal abstract void OnTabReload();
    }
    
    [DeclareFoldoutGroup("Settings")]
    [Serializable]
    public sealed class DebugTabDefinition
    {
        [Group("Tab")]
        [OnValueChanged("Editor_OnTabChanged")]
        [SerializeField] private DebugTab _tab;
        
        [Group("Settings")]
        [ShowIf("EditorProp_TabHasSettings")]
        [HideLabel, InlineProperty]
        [SerializeReference, HideReferencePicker] private DebugTabSettings _tabSettings;
        
        public DebugTab Tab => _tab;
        public DebugTabSettings TabSettings => _tabSettings;

        internal DebugTabDefinition(DebugTab tab)
        {
            _tab = tab;
            _tabSettings = _tab is IDebugTabSettings tabSettings ? tabSettings.Settings : null;
        }

        #region EDITOR - TRI INSPECTOR
        
#if UNITY_EDITOR
        [UsedImplicitly]
        private bool EditorProp_TabHasSettings => _tab != null && _tab is IDebugTabSettings;
        
        private void Editor_OnTabChanged()
        {
            _tabSettings = _tab != null && _tab is IDebugTabSettings tabSettings ? tabSettings.Settings : null;
        }
#endif
        
        #endregion
    }
}