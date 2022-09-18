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
            
            _button.onClick.AddListener(Toggle);
        }

        private void Toggle()
        {
            _content.gameObject.SetActive(!_content.gameObject.activeSelf);
            
            _arrow.localRotation = Quaternion.Euler(0, 0, _content.gameObject.activeSelf ? 0 : 90);
        }
    }
}