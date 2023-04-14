using System;
using System.Collections.Generic;
using KDebugger.Core;
using KDebugger.Core.Components;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.ShizoGames.Utilities.Scripts;
using KDebugger.Services.EventBus;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using KDebugger.Workflow.Events.Shortcuts.Panel;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace KDebugger.Services.Panel
{
    [DisallowMultipleComponent]
    public sealed class DebugPanel : DebugBehaviour, IDebugService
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
        
        private IEventBus _eventBus;
        private KSettings _settings;
        
        private bool? _cursorVisible;
        private CursorLockMode? _cursorLockMode;
        private UIUtility.Blocker _blocker;
        private readonly Stack<Object> _escapeLockStack = new Stack<Object>();
        
        public event Action<bool> PanelVisibleChanged; 
        
        public bool IsVisible => _panelContainer.IsVisible;
        
        public bool EscapeIsLocked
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
        
        private void Awake()
        {
            _panelContainer.gameObject.SetActive(false);
            
            _eventBus = KDebug.Services.Resolve<IEventBus>();
            _settings = KDebug.Services.Resolve<KSettings>();

            if (_closeButton)
            {
                _closeButton.onClick.AddListener(Invisible);
            }
            
            _eventBus.Subscribe<OpenDebugPanel>(Visible);
            _eventBus.Subscribe<CloseDebugPanel>(Invisible);
            _eventBus.Subscribe<ToggleDebugPanel>(ToggleVisibility);
        }

        private void OnDestroy()
        {
            _eventBus.Unsubscribe<OpenDebugPanel>(Visible);
            _eventBus.Unsubscribe<CloseDebugPanel>(Invisible);
            _eventBus.Unsubscribe<ToggleDebugPanel>(ToggleVisibility);
        }

        public override void OnEnabled()
        {
            
        }
        
        public override void OnDisabled()
        {
            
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
        
        public void Visible()
        {
            ChangeVisibility(true);
        }
        
        public void Invisible()
        {
            ChangeVisibility(false);
        }
        
        public void ToggleVisibility()
        {
            ChangeVisibility(!IsVisible);
        }
        
        public void ChangeVisibility(bool visible)
        {
            if (_settings.UI.OpenPanelAnimation && 
                _animation.GetClip("Panel In") != null && 
                _animation.GetClip("Panel Out") != null)
            {
                _animation.Play(visible ? "Panel In" : "Panel Out", PlayMode.StopAll);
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
                
                PanelVisibleChanged?.Invoke(true);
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
                
                PanelVisibleChanged?.Invoke(false);
            }
        }
    }
}