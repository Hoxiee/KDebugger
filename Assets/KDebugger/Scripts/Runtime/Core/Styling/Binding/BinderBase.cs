using System;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Logger;
using UnityEngine;

namespace KDebugger.Core.Styling.Binding
{
    public abstract class BinderBaseWith<T> : BinderBase where T : Behaviour
    {
        private T _component;
        
        protected T Component => _component ? _component : ThemeBinder.GetComponent<T>();

#if UNITY_EDITOR
        
        internal override TriValidationResult Validate()
        {
            return ValidateComponent();
        }
        
        /// <remarks>
        /// Only works in unity editor.
        /// </remarks>
        protected TriValidationResult ValidateComponent()
        {
            if (!ThemeBinder)
            {
                return TriValidationResult.Warning("ThemeBinder was not found");
            }
            
            if (!ThemeBinder.TryGetComponent<T>(out _))
            {
                return TriValidationResult.Error($"{typeof(T).Name} component not found");
            }
            
            return TriValidationResult.Valid;
        }
#endif
    }
    
    [Serializable]
    public abstract class BinderBase : IDisposable
    {
        protected ThemeBinder ThemeBinder { get; private set; }
        protected IDebugLogger Logger { get; private set; }
        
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
        
        public void Unbind()
        {
            OnUnbind();
        }
        
        protected abstract void OnInit();
        protected abstract void OnDispose();
        protected abstract void OnBind();
        protected abstract void OnUnbind();
        
#if UNITY_EDITOR
        /// <summary>
        /// A method for validating the binder.
        /// </summary>
        /// <remarks>
        /// Only works in unity editor.
        /// </remarks>
        internal virtual TriValidationResult Validate()
        {
            return TriValidationResult.Valid;
        }
#endif
    }
}