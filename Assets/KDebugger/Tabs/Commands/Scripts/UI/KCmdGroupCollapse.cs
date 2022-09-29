using Kato.KDebugger.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger.Tabs.Commands.UI
{
    [RequireComponent(typeof(Button))]
    public sealed class KCmdGroupCollapse : MonoBehaviour
    {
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
            ToggleCollapsing(KDebug.Tabs.GetCommands().Settings.CollapseGroupsByDefault);
        }

        public void Collapse() => ToggleCollapsing(true);
        public void Expand() => ToggleCollapsing(true);
        public void ToggleCollapsing() => ToggleCollapsing(!_content.gameObject.activeSelf);

        public void ToggleCollapsing(bool collapse)
        {
            _content.gameObject.SetActive(!collapse);
            
            _arrow.localRotation = Quaternion.Euler(0, 0, !collapse ? 0 : 90);
        }
    }
}