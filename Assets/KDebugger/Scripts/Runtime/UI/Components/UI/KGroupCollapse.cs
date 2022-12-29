using ElRaccoone.Tweens;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.UI.Components.UI
{
    [RequireComponent(typeof(Button))]
    public sealed class KGroupCollapse : MonoBehaviour
    {
        [SerializeField] private bool _collapseByDefault;
        [Space]
        [SerializeField] private RectTransform _content;
        [SerializeField] private RectTransform _arrow;

        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
            
            _button.onClick.AddListener(ToggleCollapsing);
        }

        private void Start()
        {
            ToggleCollapsing(_collapseByDefault);
        }

        public void Collapse() => ToggleCollapsing(true);
        public void Expand() => ToggleCollapsing(true);
        public void ToggleCollapsing() => ToggleCollapsing(_content.gameObject.activeSelf);

        public void ToggleCollapsing(bool collapse)
        {
            _content.gameObject.SetActive(!collapse);
            
            if (_arrow)
            {
                _arrow.TweenLocalRotationZ(!collapse ? 0 : 90, KDebug.Settings.UI.AnimationDuration).SetUseUnscaledTime(true);
            }
        }
    }
}
