using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using KDebugger.Core.Components;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.ShizoGames.ShizoUtility;
using KDebugger.Services.EventBus;
using KDebugger.Services.Settings;
using KDebugger.Services.Tabs;
using KDebugger.Services.Tools;
using KDebugger.Workflow;
using KDebugger.Workflow.Events;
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
        [SerializeField] private ToolController _toolController;
        
        [Resolve] private IEventBus _eventBus;
        [Resolve] private KSettings _settings;
        
        private bool? _cursorVisible;
        private CursorLockMode? _cursorLockMode;
        private UIUtility.Blocker _blocker;
        private readonly Stack<EscapeLockObject> _escapeLockStack = new Stack<EscapeLockObject>();

        public event Action<bool> PanelVisibilityChanged;

        public Canvas Canvas => _panelCanvas;
        public UIContainer Container => _panelContainer;
        
        public Canvas InGameCanvas => _inGameCanvas;
        public UIContainer InGameContainer => _inGameContainer;
        
        public TabController Tabs => _tabController;
        public ToolController Tools => _toolController;
        public bool IsVisible => _panelContainer.IsVisible;

        protected override void Awaked()
        {
            _tabController.Setup(_settings.Tabs);
            
            if (_closeButton)
            {
                _closeButton.onClick.AddListener(Hide);
            }
            
            // _eventBus.Subscribe<ShowDebugPanel>(Show);
            // _eventBus.Subscribe<HideDebugPanel>(Hide);
            // _eventBus.Subscribe<ToggleDebugPanel>(ToggleVisibility);
            
            _panelContainer.gameObject.SetActive(false);
        }

        protected override void Started()
        {
            
        }
        
        protected override void Destroyed()
        {
            // _eventBus.Unsubscribe<ShowDebugPanel>(Show);
            // _eventBus.Unsubscribe<HideDebugPanel>(Hide);
            // _eventBus.Unsubscribe<ToggleDebugPanel>(ToggleVisibility);
        }

        protected override void Enabled()
        {
            _eventBus.Subscribe<InputBackEvent>(OnInputBack);
        }

        protected override void Disabled()
        {
            _eventBus.Unsubscribe<InputBackEvent>(OnInputBack);
        }
        
        [MethodImpl(256)]
        public void AddEscapeLocker(Object @object, Action onInputBackEvent)
        {
            AddEscapeLocker(@object, () => true, onInputBackEvent);
        }

        public void AddEscapeLocker(Object @object, Func<bool> expression, Action onInputBackEvent)
        {
            if (_escapeLockStack.Count > 0)
            {
                if (_escapeLockStack.Peek().Object == @object) return;
            }
            
            _escapeLockStack.Push(new EscapeLockObject(@object, expression, onInputBackEvent));
        }

        public bool TryRemoveEscapeLocker(Object @object)
        {
            if (_escapeLockStack.Count > 0 && _escapeLockStack.Peek().Object == @object)
            {
                _escapeLockStack.Pop();

                return true;
            }

            return false;
        }

        [MethodImpl(256)]
        public void Show()
        {
            ChangeVisibility(true);
        }
        
        [MethodImpl(256)]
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

        private void OnInputBack()
        {
            while (_escapeLockStack.Count > 0
                   && (!_escapeLockStack.Peek().Object
                       || _escapeLockStack.Peek().Object is GameObject
                       {
                           activeSelf: false
                       }))
            {
                _escapeLockStack.Pop().OnInputBackEvent?.Invoke();
            }
            
            if (_escapeLockStack.Count == 0)
            {
                if (_settings.Shortcuts.ClosePanelOnEscape)
                {
                    Hide();
                }

                return;
            }
            
            if (_escapeLockStack.Peek().Expression.Invoke())
            {
                _escapeLockStack.Pop().OnInputBackEvent?.Invoke();
            }
        }
        
        public readonly struct EscapeLockObject
        {
            public readonly Object Object;
            public readonly Func<bool> Expression;
            public readonly Action OnInputBackEvent;

            public EscapeLockObject(Object @object, Func<bool> expression, Action onInputBackEvent)
            {
                Object = @object;
                Expression = expression;
                OnInputBackEvent = onInputBackEvent;
            }
        }
    }
}