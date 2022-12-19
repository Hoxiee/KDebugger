using System;
using KDebugger.Tabs.Commands.Helpers;
using UnityEngine;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd.Base
{
    public abstract class KDataBoundCmd : KCmd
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

            property.ValueChanged += Refresh;

            OnBind(Property.PropertyType);
            
            var value = Property.GetValue();
            
            // if (value != _prevValue)
            // {
            //     try
            //     {
            //         OnValueUpdated(value);
            //     }
            //     catch (Exception e)
            //     {
            //         Debug.LogException(e);
            //     }
            // }

            _prevValue = value;
        }

        protected void UpdateValue(object value)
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
                    OnValueUpdated(value);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }

            _prevValue = value;
        }

        private void Refresh(KProperty property) => Refresh();

        protected abstract void OnBind(Type type);
        protected abstract void OnValueUpdated(object newValue);
        
        public abstract bool CanBind(Type type);
    }
}