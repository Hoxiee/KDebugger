using KDebugger.Services.Settings;
using KDebugger.Tweening;
using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Core.Components
{
    [RequireComponent(typeof(Button))]
    [AddComponentMenu(MenuPaths.UI + "Group Collapse")]
    public sealed class GroupCollapse : DebugBehaviour
    {
        [SerializeField] private bool _useDefaultSettings = true;
        
        [Tooltip("Only works when `_useDefaultSettings` is true.")]
        [SerializeField] private bool _collapseByDefault;
        
        [Space]
        [SerializeField] private RectTransform _content;
        [SerializeField] private RectTransform _arrow;
        
        [Resolve] private KSettings _settings;
        
        private Button _button;
        
        protected override void Awaked()
        {
            _button = GetComponent<Button>();
            
            _button.onClick.AddListener(ToggleCollapsing);
        }

        protected override void Started()
        {
            if (!_useDefaultSettings) return;
            
            ToggleCollapsing(_collapseByDefault);
        }
        
        public void Collapse() => ToggleCollapsing(true);
        public void Expand() => ToggleCollapsing(false);
        public void ToggleCollapsing() => ToggleCollapsing(_content.gameObject.activeSelf);
        
        public void ToggleCollapsing(bool collapse)
        {
            _content.gameObject.SetActive(!collapse);
            
            if (!_arrow) return;
            
            var rotation = !collapse ? 0 : 90;

            if (gameObject.activeInHierarchy && _settings.UI.Styling.Animations.Enabled)
            {
                this.CreateTween(_arrow.localEulerAngles.z, rotation, _settings.UI.Styling.Animations.AnimationDuration)
                    .WithTimeKind(TimeKind.UnscaledTime)
                    .Run(_arrow, (v, target) => target.localEulerAngles = new Vector3(target.localEulerAngles.x, target.localEulerAngles.z, v));
            }
            else
            {
                _arrow.localRotation = Quaternion.Euler(0, 0, rotation);
            }
        }
    }
}
