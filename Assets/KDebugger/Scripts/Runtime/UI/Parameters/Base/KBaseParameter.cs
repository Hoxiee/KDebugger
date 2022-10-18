using System;
using TMPro;
using UnityEngine;

namespace KDebugger.UI.Parameters.Base
{
    [DisallowMultipleComponent]
    public abstract class KBaseParameter : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _labelText;

        public abstract event Action<object> ValueChanged;

        public string LabelText
        {
            get => _labelText.text;
            set => _labelText.SetText(value);
        }

        public abstract void Setup(object defaultValue);
        public abstract object GetValue();
    }
}