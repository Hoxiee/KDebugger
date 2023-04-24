using System;
using KDebugger.Services.Logger;
using UnityEngine;

namespace KDebugger.Core.Styling.Binding
{
    public abstract class BinderBaseWith<T> : BinderBase where T : Behaviour
    {
        public override Type ComponentType => typeof(T);
        
        private T _component;
        
        protected T Component => _component ? _component : ThemeBinder.GetComponent<T>();
        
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
        protected ThemeBinder ThemeBinder { get; private set; }
        protected IDebugLogger Logger { get; private set; }
        
        public abstract Type ComponentType { get; }
        
        public void Init(ThemeBinder themeBinder, IDebugLogger logger)
        {
            ThemeBinder = themeBinder;
            Logger = logger;
            
            OnInit();
        }
        
        public void Dispose()
        {
            OnDispose();
        }
        
        public void Bind()
        {
            OnBind();
        }
        
        protected abstract void OnInit();
        protected abstract void OnDispose();
        protected abstract void OnBind();
    }
}