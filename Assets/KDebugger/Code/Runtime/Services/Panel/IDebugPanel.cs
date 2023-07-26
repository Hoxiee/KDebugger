using System;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Tabs;
using UnityEngine;

namespace KDebugger.Services.Panel
{
    public interface IDebugPanel : IDebugService
    {
        public Canvas Canvas { get; }
        
        public event Action<bool> PanelVisibilityChanged;
        
        public TabController Tabs { get; }
        public bool IsVisible { get; }
        
        public void AddEscapeLocker(UnityEngine.Object @object, Action onInputBackEvent);
        public void AddEscapeLocker(UnityEngine.Object @object, Func<bool> expression, Action onInputBackEvent);
        public bool TryRemoveEscapeLocker(UnityEngine.Object @object);
        
        public void Show();
        public void Hide();
        public void ToggleVisibility();
        public void ChangeVisibility(bool visible);
        
    }
}