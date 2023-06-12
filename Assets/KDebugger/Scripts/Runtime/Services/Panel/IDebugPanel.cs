using System;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Tabs;

namespace KDebugger.Services.Panel
{
    public interface IDebugPanel : IDebugService
    {
        public event Action<bool> PanelVisibilityChanged;
        
        public TabController Tabs { get; }
        public bool IsVisible { get; }
        public bool IsEscapeLocked { get; }
        
        public void Setup(DebugTabDefinition[] tabs);
        
        public void AddEscapeLocker(UnityEngine.Object @object);
        public void RemoveEscapeLocker(UnityEngine.Object @object);
        
        public void Show();
        public void Hide();
        public void ToggleVisibility();
        public void ChangeVisibility(bool visible);
        
    }
}