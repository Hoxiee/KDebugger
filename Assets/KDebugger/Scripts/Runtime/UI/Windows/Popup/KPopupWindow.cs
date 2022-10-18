using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.UI.Windows.Popup
{
    [DisallowMultipleComponent]
    public sealed class KPopupWindow : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private RectTransform _container;
        [SerializeField] private RectTransform _blocker;
        
        [Header("Components")]
        [SerializeField] private Button _closeButton;
        [SerializeField] private TextMeshProUGUI _title;
        
        public event Action WindowOpen;
        public event Action WindowClose;

        private void Awake()
        {
            _closeButton.onClick.AddListener(Close);
        }

        public void SetTitle(string text)
        {
            _title.SetText(text);
        }

        public void Open() => SetVisibility(true);
        public void Close() => SetVisibility(false);
        public void Toggle() => SetVisibility(!_container.gameObject.activeSelf);
        
        public void SetVisibility(bool active)
        {
            _container.gameObject.SetActive(active);
            _blocker.gameObject.SetActive(active);
            
            if (active)
            {
                WindowOpen?.Invoke();
            }
            else
            {
                WindowClose?.Invoke();
            }
        }
    }
}