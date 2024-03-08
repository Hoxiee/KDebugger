using System;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.VisualParameters.Parameters.Impl.WithDataBinding
{
    public sealed class ActionVisualParameter : VisualParameter<Action>
    {
        [SerializeField] private Button _invokeButton;
        
        public override bool CanBind(Type type)
        {
            return type == typeof(Action) && !type.IsGenericType;
        }
        
        protected override void OnSetup(Type specificType)
        {
            _invokeButton.onClick.AddListener(Button_OnClick);
        }
        
        protected override void OnVisualize(Action value)
        {
        }

        protected override void OnReadOnly()
        {
            _invokeButton.interactable = false;
        }

        protected override void OnEditable()
        {
            _invokeButton.interactable = true;
        }
        
        private void Button_OnClick()
        {
            Value?.Invoke();
        }
    }
}