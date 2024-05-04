using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Demo
{
    public class DemoButtons : MonoBehaviour
    {
        [SerializeField] private Button _logInfo;
        [SerializeField] private Button _logWarning;
        [SerializeField] private Button _logError;

        [Space]
        [SerializeField] private Button _initPanel;

        private void Awake()
        {
            _logInfo.onClick.AddListener(() => Debug.Log("Debug.Log()"));
            _logWarning.onClick.AddListener(() => Debug.LogWarning("Debug.LogWarning()"));
            _logError.onClick.AddListener(() => Debug.LogError("Debug.LogError()"));
            
            _initPanel.onClick.AddListener(() => KDebug.Init());
        }

        private void Update()
        {
            _initPanel.gameObject.SetActive(!KDebug.Initialized);
        }
    }
}