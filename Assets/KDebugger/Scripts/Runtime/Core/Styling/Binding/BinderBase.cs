using System;

namespace KDebugger.Core.Styling.Binding
{
    public abstract class BinderBase : IDisposable
    {
        public abstract Type ComponentType { get; }

        public void Init(ThemeBinder binder)
        {
            OnInit(binder);
        }
        
        public void Dispose()
        {
            OnDispose();
        }
        
        public void Bind(Theme.ThemeEntry entry)
        {
            OnBind(entry);
        }
        
        protected abstract void OnInit(ThemeBinder binder);
        protected abstract void OnDispose();
        protected abstract void OnBind(Theme.ThemeEntry entry);
    }
}