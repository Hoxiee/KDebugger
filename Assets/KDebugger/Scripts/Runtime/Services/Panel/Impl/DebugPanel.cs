using System;
using System.Collections.Generic;
using KDebugger.Core.Components;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.ShizoGames.ShizoUtility;
using KDebugger.Services.EventBus;
using KDebugger.Services.Settings;
using KDebugger.Services.Tabs;
using KDebugger.Workflow;
using KDebugger.Workflow.Shortcuts.Panel;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace KDebugger.Services.Panel
{
    [DisallowMultipleComponent]
    public sealed class DebugPanel : DebugBehaviour, IDebugPanel
    {
        [Header("Components - Panel")]
        [SerializeField] private Canvas _panelCanvas;
        [SerializeField] private UIContainer _panelContainer;
        
        [Header("Components - In Game")]
        [SerializeField] private Canvas _inGameCanvas;
        [SerializeField] private UIContainer _inGameContainer;
        
        [Header("Components - Other")]
        [SerializeField] private Button _closeButton;
        [SerializeField] private Animation _animation;
        [SerializeField] private TabController _tabController;
        
        [Resolve] private IEventBus _eventBus;
        [Resolve] private KSettings _settings;
        
        private bool? _cursorVisible;
        private CursorLockMode? _cursorLockMode;
        private UIUtility.Blocker _blocker;
        private readonly Stack<Object> _escapeLockStack = new Stack<Object>();
        
        public event Action<bool> PanelVisibilityChanged;
        
        public TabController Tabs => _tabController;
        public bool IsVisible => _panelContainer.IsVisible;
        
        public bool IsEscapeLocked
        {
            get
            {
                var isLocked = false;

                for (var i = 0; i < _escapeLockStack.Count - 1; i++)
                {
                    if (_escapeLockStack.Peek())
                    {
                        isLocked = true;
                        
                        break;
                    }
                    
                    _escapeLockStack.Pop();
                }

                return isLocked;
            }
        }

        protected override void Awaked()
        {
            _tabController.Setup(_settings.Tabs);
            
            if (_closeButton)
            {
                _closeButton.onClick.AddListener(Hide);
            }
            
            _eventBus.Subscribe<ShowDebugPanel>(Show);
            _eventBus.Subscribe<HideDebugPanel>(Hide);
            _eventBus.Subscribe<ToggleDebugPanel>(ToggleVisibility);
            
            _panelContainer.gameObject.SetActive(false);
        }

        protected override void Started()
        {
            
        }
        
        protected override void Destroyed()
        {
            _eventBus.Unsubscribe<ShowDebugPanel>(Show);
            _eventBus.Unsubscribe<HideDebugPanel>(Hide);
            _eventBus.Unsubscribe<ToggleDebugPanel>(ToggleVisibility);
        }

        protected override void Enabled()
        {
            
        }

        protected override void Disabled()
        {
            
        }

        public void Setup(DebugTabDefinition[] tabs)
        {
            Tabs.Add(tabs);
        }
        
        public void AddEscapeLocker(Object @object)
        {
            if (_escapeLockStack.Peek() == @object) return;
            
            _escapeLockStack.Push(@object);
        }
        
        public void RemoveEscapeLocker(Object @object)
        {
            if (_escapeLockStack.Peek() != @object) return;
            
            _escapeLockStack.Pop();
        }
        
        public void Show()
        {
            ChangeVisibility(true);
        }
        
        public void Hide()
        {
            ChangeVisibility(false);
        }
        
        public void ToggleVisibility()
        {
            ChangeVisibility(!IsVisible);
        }
        
        public void ChangeVisibility(bool visible)
        {
            const string panelIn = "Panel In";
            const string panelOut = "Panel Out";
            
            if (_settings.UI.OpenPanelAnimation && 
                !_animation.GetClip(panelIn) && 
                !_animation.GetClip(panelOut))
            {
                _animation.Play(visible ? panelIn : panelOut, PlayMode.StopAll);
            }
            else
            {
                _panelContainer.gameObject.SetActive(visible);
                _panelContainer.CanvasGroup.alpha = 1f;
            }
            
            if (visible)
            {
                _blocker = UIUtility.CreateBlocker(_panelCanvas, _panelCanvas.transform as RectTransform);
                
                if (_settings.UI.AutoShowCursor)
                {
                    _cursorVisible = Cursor.visible;
                    _cursorLockMode = Cursor.lockState;

                    Cursor.visible = true;
                    Cursor.lockState = CursorLockMode.None;
                }
                
                PanelVisibilityChanged?.Invoke(true);
            }
            else
            {
                UIUtility.DestroyBlocker(_blocker);
                
                if (_settings.UI.AutoShowCursor)
                {
                    if (_cursorVisible.HasValue)
                    {
                        Cursor.visible = _cursorVisible.Value;
                        _cursorVisible = null;
                    }

                    if (_cursorLockMode.HasValue)
                    {
                        Cursor.lockState = _cursorLockMode.Value;
                        _cursorLockMode = null;
                    }
                }
                
                PanelVisibilityChanged?.Invoke(false);
            }
        }
    }
}