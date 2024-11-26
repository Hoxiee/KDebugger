using System;
using KDebugger.Core;
using KDebugger.Core.Providers;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.VisualParameters.Parameters;
using KDebugger.Workflow;
using NiGames.Essentials;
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
        [Title("Cmd Config")]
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
        [Title("Cmd Config")]
        [SerializeField] private TextMeshProUGUI _title;

        public string Title
        {
            get => _title.text;
            set => _title.SetText(value);
        }
        
        public DebugCmdData Data { get; private set; }

        public virtual void Refresh()
        {
            if (Property == null) return;
            
            RefreshFromGetter();
        }

        public virtual void Dispose()
        {
        }

        protected sealed override void OnSetup(Type specificType)
        {
        }

        void IDebugCmd.SetData(DebugCmdData data)
        {
            if (!Data.Equals(default)) return;
            
            Data = data;
            Title = data.Title;
            
            BindProperty(Data.Property);
            
            this.EnsureServicesWithAttributes();
            
            OnBind(Data.Property.PropertyType);
            
            Property.ValueChanged += Refresh;
        }

        protected override void Enabled()
        {
            if (!DidStart) return;
            
            base.Enabled();
            
            if (!Data.IsProperty) return;
            
            Property.ValueChanged += Refresh;
        }

        protected override void Disabled()
        {
            base.Disabled();
            
            if (!Data.IsProperty) return;
            
            Property.ValueChanged -= Refresh;
        }

        private void Refresh(PropertyProvider arg)
        {
            Refresh();
        }

        protected abstract void OnBind(Type type);
        protected abstract override void OnVisualize(object value);
    }
}