using System;
using UnityEngine;

namespace KDebugger.Services.Styling.Binding
{
    public abstract class BinderBaseWith<T> : BinderBase where T : Behaviour
    {
        protected override void OnBind(ThemeBinder themeBinder)
        {
            OnBind(themeBinder.GetComponent<T>());
        }
        
        protected override void OnUnbind(ThemeBinder themeBinder)
        {
            OnUnbind(themeBinder.GetComponent<T>());
        }

        protected abstract void OnBind(T component);
        protected abstract void OnUnbind(T component);
    }
    
    [Serializable]
    public abstract class BinderBase : IDisposable
    {
        public void Init()
        {
            OnInit();
        }
        
        public void Dispose()
        {
            OnDispose();
        }
        
        public void Bind(ThemeBinder themeBinder)
        {
            OnBind(themeBinder);
        }
        
        public void Unbind(ThemeBinder themeBinder)
        {
            OnUnbind(themeBinder);
        }
        
        protected abstract void OnInit();
        protected abstract void OnDispose();
        protected abstract void OnBind(ThemeBinder themeBinder);
        protected abstract void OnUnbind(ThemeBinder themeBinder);
    }
}