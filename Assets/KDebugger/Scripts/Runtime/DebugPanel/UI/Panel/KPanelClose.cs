using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.DebugPanel.UI.Panel
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public sealed class KPanelClose : MonoBehaviour
    {
        private void Awake()
        {
            var debugPanel = GetComponentInParent<KDebugPanel>();
            
            GetComponent<Button>().onClick.AddListener(() => debugPanel.Close());
        }
    }
}