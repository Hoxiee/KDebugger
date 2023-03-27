using System;
using KDebugger.Packages.Essentials.Tabs.Commands.Helpers;
using UnityEngine;

namespace KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd.Base
{
    public abstract class KDataBoundCmd : KCmdBase
    {
        private object _prevValue;
        private bool _alreadyStarted;

        protected KProperty Property { get; private set; }

        protected override void Start()
        {
            base.Start();
        
            Refresh();
            
            _alreadyStarted = true;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
        
            if (!_alreadyStarted) return;
            if (Property == null) return;
            
            Property.ValueChanged += Refresh;
                
            Refresh();
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            if (Property == null) return;
            
            Property.ValueChanged -= Refresh;
        }

        public void Bind(string title, KProperty property)
        {
            Title.SetText(title);
            Property = property;

            Property.ValueChanged += Refresh;

            OnBind(Property.PropertyType);
            
            _prevValue = Property.GetValue();
        }

        protected void SetValue(object value)
        {
            if (value == _prevValue) return;
            
            Property.SetValue(value);
            
            _prevValue = value;
        }

        protected override void Refresh()
        {
            if (Property == null) return;

            var value = Property.GetValue();

            if (value != _prevValue)
            {
                try
                {
                    OnValueChanged(value);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }

            _prevValue = value;
        }

        private void Refresh(KProperty property) => Refresh();

        public abstract bool CanBind(Type type);
        
        protected abstract void OnBind(Type type);
        protected abstract void OnValueChanged(object newValue);
    }
}