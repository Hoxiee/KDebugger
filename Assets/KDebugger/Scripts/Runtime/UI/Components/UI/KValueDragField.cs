using TMPro;
using UnityEngine;

namespace KDebugger.UI.Components.UI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("KDebugger/UI/K Value Drag Field")]
    public sealed class KValueDragField : MonoBehaviour
    {
        [SerializeField] private KValueDragHandler _valueDragHandler;
        [SerializeField] private TMP_InputField _inputField;

        internal KValueDragHandler ValueDragHandler => _valueDragHandler;
        internal TMP_InputField InputField => _inputField;

        public string Value
        {
            get => _inputField.text;
            set => _inputField.text = value;
        }

        public void Setup(string defaultValue)
        {
            Value = defaultValue;
        }
    }
}