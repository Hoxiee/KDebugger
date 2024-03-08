using System;
using KDebugger.Core;
using KDebugger.Services.VisualParameters.Parameters;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;

namespace KDebugger.Tabs.Commands.Cmd
{
    public interface IDebugCmd : IDisposable
    {
        string Title { get; set; }
        DebugCmdData Data { get; }
        
        void Refresh();
        
        internal void SetData(DebugCmdData data);
    }
    
    [DisallowMultipleComponent]
    public abstract class DebugCmd : DebugBehaviour, IDebugCmd
    {
        [Title("Cmd Config", DrawLine = true)]
        [SerializeField] private TextMeshProUGUI _title;

        public string Title
        {
            get => _title.text;
            set => _title.SetText(value);
        }
        
        public DebugCmdData Data { get; private set; }

        public virtual void Refresh()
        {
        }
        
        public virtual void Dispose()
        {
        }

        void IDebugCmd.SetData(DebugCmdData data)
        {
            if (!Data.Equals(default)) return;
            
            Data = data;
        }
    }
    
    [DisallowMultipleComponent]
    public abstract class DebugCmdWithDataBinding : VisualParameter<object>, IDebugCmd
    {
        [Title("Cmd Config", DrawLine = true)]
        [SerializeField] private TextMeshProUGUI _title;

        public string Title
        {
            get => _title.text;
            set => _title.SetText(value);
        }
        
        public DebugCmdData Data { get; private set; }

        public virtual void Refresh()
        {
        }

        public virtual void Dispose()
        {
        }
        
        void IDebugCmd.SetData(DebugCmdData data)
        {
            if (!Data.Equals(default)) return;
            
            Data = data;
        }
        
        // protected VisualParameter<T> Parameter;
        
        // private object _prevValue;
        // private bool _didStart;
        //
        // protected PropertyProvider Property { get; private set; }
        //
        // protected override void Started()
        // {
        //     Refresh();
        //     
        //     _didStart = true;
        // }
        //
        // protected override void Enabled()
        // {
        //     if (!_didStart) return;
        //     if (Property == null) return;
        //     
        //     Property.ValueChanged += Refresh;
        //     
        //     Refresh();
        //     
        //     Parameter.RefreshFromSetter();
        // }
        //
        // protected override void Disabled()
        // {
        //     if (Property == null) return;
        //     
        //     Property.ValueChanged -= Refresh;
        // }
        //
        // public void Bind(string title, PropertyProvider property)
        // {
        //     Title.SetText(title);
        //     Property = property;
        //
        //     Property.ValueChanged += Refresh;
        //
        //     OnBind(Property.PropertyType);
        //     
        //     _prevValue = Property.GetValue();
        // }
        //
        // protected void SetValue(object value)
        // {
        //     if (value == _prevValue) return;
        //     
        //     Property.SetValue(value);
        //     
        //     _prevValue = value;
        // }
        //
        // protected override void Refresh()
        // {
        //     if (Property == null) return;
        //
        //     var value = Property.GetValue();
        //
        //     if (value != _prevValue)
        //     {
        //         try
        //         {
        //             OnVisualize(value);
        //         }
        //         catch (Exception e)
        //         {
        //             Debug.LogException(e);
        //         }
        //     }
        //
        //     _prevValue = value;
        // }
        //
        // private void Refresh(PropertyProvider property) => Refresh();
        //
        // protected abstract void OnBind(Type type);
        // protected abstract void OnVisualize(object value);
    }
}