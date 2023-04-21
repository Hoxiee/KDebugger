using System;
using KDebugger.Core.Logger;
using UnityEngine;

namespace KDebugger.Core.Styling.Binding
{
    public abstract class BinderBaseWith<T> : BinderBase where T : MonoBehaviour
    {
        public override Type ComponentType => typeof(T);
        
        private T _component;
        
        protected T Component => _component ? _component : Binder.GetComponent<T>();
        
        protected bool HasComponent
        {
            get
            {
                if (Component) return true;

#if UNITY_EDITOR
                if (!Application.isPlaying) return false;
#endif
                
                Logger.LogError(ComponentType.Name, "component not found");

                return false;
            }
        }
    }
    
    public abstract class BinderBase : IDisposable
    {
        protected ThemeBinder Binder { get; private set; }
        protected IDebugLogger Logger { get; private set; }
        
        public abstract Type ComponentType { get; }

        public void Init(ThemeBinder binder, IDebugLogger logger)
        {
            Binder = binder;
            Logger = logger;
            
            OnInit();
        }
        
        public void Dispose()
        {
            OnDispose();
        }
        
        public void Bind(Theme.ThemeEntry entry)
        {
            OnBind(entry);
        }
        
        protected abstract void OnInit();
        protected abstract void OnDispose();
        protected abstract void OnBind(Theme.ThemeEntry entry);
    }
}