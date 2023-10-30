using System;
using KDebugger.Core.Components;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Tabs;
using KDebugger.Services.Tools;
using UnityEngine;

namespace KDebugger.Services.Panel
{
    public interface IDebugPanel : IDebugService
    {
        public Canvas Canvas { get; }
        public UIContainer Container { get; }
        
        public Canvas InGameCanvas { get; }
        public UIContainer InGameContainer { get; }
        
        public event Action<bool> PanelVisibilityChanged;
        
        public TabController Tabs { get; }
        public ToolController Tools { get; }
        public bool IsVisible { get; }
        
        public void AddEscapeLocker(UnityEngine.Object @object, Action onInputBackEvent);
        public void AddEscapeLocker(UnityEngine.Object @object, Func<bool> expression, Action onInputBackEvent);
        public bool TryRemoveEscapeLocker(UnityEngine.Object @object);

        public void Show(Type tabType);
        public void Show(byte tabIndex);
        public void Show<TTab>() where TTab : DebugTab; 
        public void Show();
        public void Hide();
        public void ToggleVisibility();
        public void ChangeVisibility(bool visible);
    }
}