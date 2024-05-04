using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using KDebugger.Core;
using KDebugger.Core.Components;
using KDebugger.Plugins.ShizoGames.ShizoUtility;
using KDebugger.Services.EventBus;
using KDebugger.Services.Panel.Internal;
using KDebugger.Services.Panel.Internal.Triggers;
using KDebugger.Services.Settings;
using KDebugger.Services.Panel.Tabs;
using KDebugger.Workflow;
using KDebugger.Workflow.Events;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace KDebugger.Services.Panel
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(31999)]
    public sealed class DebugPanel : DebugBehaviour, IDebugPanel
    {
        [Header("Components - Panel")]
        [SerializeField] private Canvas _panelCanvas;
        [SerializeField] private UIContainer _panelContainer;
        
        [Header("Components - In Game")]
        [SerializeField] private Canvas _inGameCanvas;
        [SerializeField] private UIContainer _inGameContainer;
        
        [SerializeField] private UIContainer _toolContainer;
        [SerializeField] private UIContainer _openTriggersContainer;
        
        [Header("Components - Other")]
        [SerializeField] private Button _closeButton;
        [SerializeField] private Animation _animation;
        [SerializeField] private TabController _tabController;
        
        [Resolve] private IEventBus _eventBus;
        [Resolve] private KSettings _settings;

        private bool _firstShow;
        private bool? _cursorVisible;
        private CursorLockMode? _cursorLockMode;
        private UIUtility.Blocker _blocker;
        private readonly Stack<EscapeLockObject> _escapeLockStack = new Stack<EscapeLockObject>();

        public event Action<bool> PanelVisibilityChanged;

        public Canvas Canvas => _panelCanvas;
        public UIContainer Container => _panelContainer;
        
        public Canvas InGameCanvas => _inGameCanvas;
        public UIContainer InGameContainer => _inGameContainer;
        
        public UIContainer ToolContainer => _toolContainer;
        public List<OpenPanelTrigger> ActiveOpenTriggers { get; } = new List<OpenPanelTrigger>();
        
        public TabController Tabs => _tabController;
        public bool IsVisible => _panelContainer.IsVisible;

        protected override void Awaked()
        {
            KDebug.Services.RegisterInstance<IDebugPanel>(this);
            
            _tabController.Setup(_settings.Tabs);
            
            GetComponentInChildren<ControlBar>().CreateTabs();
            
            // TODO: Add possibility to adding external triggers
            if ((_settings.UI.OpenTrigger.SelectedTypes & 
                 KSettings.UISettings.OpenTriggerSettings.SelectedTriggerTypes.InvisibleTrigger) != 0)
            {
                AddOpenTrigger(Resources.Load<InvisibleTrigger>("KDebugger/Internal/Triggers/Invisible"));
            }
            if ((_settings.UI.OpenTrigger.SelectedTypes & 
                 KSettings.UISettings.OpenTriggerSettings.SelectedTriggerTypes.ScreenButton) != 0)
            {
                AddOpenTrigger(Resources.Load<ScreenButtonTrigger>("KDebugger/Internal/Triggers/Screen Button"));
            }

            _panelContainer.CanvasGroup.alpha = _settings.UI.Styling.BackgroundAlpha;
            
            if (_closeButton)
            {
                _closeButton.onClick.AddListener(Hide);
            }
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

        public void AddOpenTrigger(OpenPanelTrigger trigger)
        {
            if (!trigger) return;
            if (ActiveOpenTriggers.Contains(trigger)) return;
            
            var instance = Instantiate(trigger, _openTriggersContainer);
            
            ActiveOpenTriggers.Add(instance);
        }

        public void Show(Type tabType)
        {
            ChangeVisibility(true);
            
            Tabs.Show(tabType);
        }

        public void Show(byte tabIndex)
        {
            ChangeVisibility(true);

            Tabs.ShowByIndex(tabIndex);
        }

        public void Show<TTab>() where TTab : DebugTab
        {
            ChangeVisibility(true);
            
            Tabs.Show<TTab>();
        }
        
        public void Show()
        {
            if (!_firstShow)
            {
                Tabs.ShowByIndex(0);
                
                _firstShow = true;
            }
            
            ChangeVisibility(true);
        }
        
        public void Hide()
        {
            ChangeVisibility(false);
        }
        
        public void ToggleVisibility()
        {
            if (!_firstShow && !IsVisible)
            {
                Tabs.ShowByIndex(0);
                
                _firstShow = true;
            }
            
            ChangeVisibility(!IsVisible);
        }
        
        public void ChangeVisibility(bool visible)
        {
            const string panelIn = "Panel In";
            const string panelOut = "Panel Out";
            
            if (_settings.UI.Styling.Animations.OpenPanelAnimation && 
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
            }
            
            PanelVisibilityChanged?.Invoke(visible);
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