using Kato.KDebugger.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger
{
    [RequireComponent(typeof(Button))]
    public sealed class TempOpenDebugPanel : MonoBehaviour
    {
        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(() => KDebug.Instance.ShowDebugPanel());
        }
    }
}