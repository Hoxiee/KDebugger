using System.Runtime.CompilerServices;
using NiDebugger.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace NiDebugger.Core.Components
{
    [RequireComponent(typeof(Button))]
    [AddComponentMenu(Constants.Menu.UI + "Group Collapse")]
    public sealed class GroupCollapse : NiBehaviour
    {
        [SerializeField] private bool _useDefaultSettings = true;
        
        [Tooltip("Only works when `_useDefaultSettings` is true.")]
        [SerializeField] private bool _collapseByDefault;
        
        [Space]
        [SerializeField] private RectTransform _content;
        [SerializeField] private RectTransform _arrow;
        
        private Button _button;
        
        protected override void Awaked()
        {
            _button = GetComponent<Button>();
            
            _button.onClick.AddListener(() => Toggle());
        }

        protected override void Started()
        {
            if (!_useDefaultSettings) return;
            
            SetCollapse(_collapseByDefault);
        }
        
        [MethodImpl(256)]
        public void Collapse()
        {
            SetCollapse(true);
        }

        [MethodImpl(256)]
        public void Expand()
        {
            SetCollapse(false);
        }

        [MethodImpl(256)]
        public void Toggle()
        {
            SetCollapse(_content.gameObject.activeSelf);
        }

        public void SetCollapse(bool collapse)
        {
            _content.gameObject.SetActive(!collapse);
            
            if (!_arrow) return;
            
            var rotation = !collapse ? 0 : 90;
            
            Tween.CreateTween(_arrow.localEulerAngles.z, rotation).Run(_arrow, (v, target) =>
            {
                target.localEulerAngles = new Vector3(target.localEulerAngles.x, target.localEulerAngles.z, v);
            });
        }
    }
}
