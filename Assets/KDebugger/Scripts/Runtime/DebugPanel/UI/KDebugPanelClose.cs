using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger.Runtime.DebugPanel.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public sealed class KDebugPanelClose : MonoBehaviour
    {
        private void Awake()
        {
            var debugPanel = GetComponentInParent<KDebugPanel>();
            
            GetComponent<Button>().onClick.AddListener(() => debugPanel.Close());
        }
    }
}