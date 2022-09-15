using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger.Runtime.UI.Components
{
    [RequireComponent(typeof(Toggle))]
    [AddComponentMenu("KDebugger/UI/K Toggle Splitter")]
    public class KToggleSplitter : MonoBehaviour
    {
        [SerializeField] private bool _subscribe;
        [Space]
        [SerializeField] private Toggle.ToggleEvent _toggleOn = new Toggle.ToggleEvent();
        [SerializeField] private Toggle.ToggleEvent _toggleOff = new Toggle.ToggleEvent();

        private Toggle _toggle;

        private void Awake()
        {
            _toggle = GetComponent<Toggle>();

            if (_subscribe)
            {
                _toggle.onValueChanged.AddListener(UpdateValue);
            }
        }

        public void UpdateValue(bool isOn)
        {
            if (isOn)
            {
                _toggleOn?.Invoke(true);
            }
            else
            {
                _toggleOff?.Invoke(false);
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!_subscribe) return; 
            if (_toggle) return;
            
            _toggle = GetComponent<Toggle>();
            _toggle.onValueChanged.AddListener(UpdateValue);
        }
#endif
    }
}