using KDebugger.Core;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Panel.Tabs
{
    [DisallowMultipleComponent]
    public abstract class DebugTab : DebugBehaviour
    {
        public bool IsSetup { get; private set; }
        public bool InvokeTabEnterOnStarted { get; private set; }
        
        [Title("Tab Setup")]
        [SerializeField] private bool _createButton = true;
        
        [ShowIf(nameof(_createButton))]
        [SerializeField] private Sprite _buttonIcon;
        
        [HideIf(nameof(_createButton))]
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
            
            OnSetupViews();
            
            if (InvokeTabEnterOnStarted)
            {
                OnTabEnter();

                InvokeTabEnterOnStarted = false;
            }
            
            IsSetup = true;
        }
        
        internal void Setup(TabController controller, TabButton tabButton = null, DebugTabSettings settings = null, 
            bool forceSetupOnFirstPass = false)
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
            
            OnSetup(controller);

            if (forceSetupOnFirstPass)
            {
                InvokeTabEnterOnStarted = false;
                Started();
            }

            _controller = controller;
            
            gameObject.SetActive(true);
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

        public abstract string ModuleName { get; }
        
        protected abstract void OnSetup(TabController controller);
        protected abstract void OnSetupViews();
        protected abstract void OnDispose();
        
        internal abstract void OnTabEnter();
        internal abstract void OnTabExit();
        internal abstract void OnTabReload();
    }
}