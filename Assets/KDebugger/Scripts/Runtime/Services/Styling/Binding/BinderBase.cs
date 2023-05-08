using System;
using KDebugger.Plugins.TriInspector;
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

#if UNITY_EDITOR
        internal override TriValidationResult Validate(ThemeBinder themeBinder)
        {
            return ValidateComponent(themeBinder);
        }
        
        /// <remarks>
        /// Only works in unity editor.
        /// </remarks>
        protected TriValidationResult ValidateComponent(ThemeBinder themeBinder)
        {
            if (!themeBinder)
            {
                return TriValidationResult.Warning("ThemeBinder was not found");
            }
            
            if (!themeBinder.TryGetComponent<T>(out _))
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
        
#if UNITY_EDITOR
        /// <summary>
        /// A method for validating the binder.
        /// </summary>
        /// <remarks>
        /// Only works in unity editor.
        /// </remarks>
        internal virtual TriValidationResult Validate(ThemeBinder themeBinder)
        {
            return TriValidationResult.Valid;
        }
#endif
    }
}