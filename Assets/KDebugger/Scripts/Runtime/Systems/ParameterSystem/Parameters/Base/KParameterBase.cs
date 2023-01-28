using System;
using TMPro;
using UnityEngine;

namespace KDebugger.Systems.ParameterSystem.Parameters.Base
{
    [DisallowMultipleComponent]
    public abstract class KParameterBase : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _labelText;

        public event Action<object> ValueChanged;

        protected string Label
        {
            get => _labelText.text;
            set => _labelText.SetText(value);
        }

        public void Setup<T>(T defaultValue, string label = null)
        {
            Setup(defaultValue, typeof(T), label);
        }

        public abstract void Setup(object defaultValue, Type type = null, string label = null);
        public abstract bool CanBind(Type type);
        public abstract object GetValue();
        public abstract void SetValue(object newValue, bool silent = false);

        protected virtual void OnValueChanged(bool silent = false)
        {
            if (!silent) ValueChanged?.Invoke(GetValue());
        }

        protected virtual void OnValueChanged(object value, bool silent = false)
        {
            if (!silent) ValueChanged?.Invoke(value);
        }
    }
}