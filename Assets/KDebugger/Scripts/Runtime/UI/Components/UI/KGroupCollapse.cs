using KDebugger.Plugins.UnityTweens2;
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
            
            if (!_arrow) return;
            
            var rotation = !collapse ? 0 : 90;
            
            if (KDebug.Settings.UI.EnableAnimations)
            {
                _arrow.TweenLocalRotationZ(rotation, KDebug.Settings.UI.AnimationDuration).SetUseUnscaledTime(true);
            }
            else
            {
                _arrow.localRotation = Quaternion.Euler(0, 0, rotation);
            }
        }
    }
}
