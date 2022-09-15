using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger.Runtime.UI.Components
{
    [AddComponentMenu("KDebugger/UI/K Toggle Visualize")]
    [RequireComponent(typeof(Toggle))]
    public class KToggleVisualize : MonoBehaviour
    {
        [SerializeField] private bool _subscribe;
        [Space]
        [SerializeField] private GameObject _onDisplay;
        [SerializeField] private GameObject _offDisplay;

        private Toggle _toggle;

        private void Awake()
        {
            _toggle = GetComponent<Toggle>();

            if (_subscribe)
            {
                _toggle.onValueChanged.AddListener(UpdateDisplay);
            }
        }

        public void UpdateDisplay(bool isOn)
        {
            _onDisplay.SetActive(isOn);
            _offDisplay.SetActive(!isOn);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!_subscribe) return; 
            if (_toggle) return;
            
            _toggle = GetComponent<Toggle>();
            _toggle.onValueChanged.AddListener(UpdateDisplay);
        }
#endif
    }
}