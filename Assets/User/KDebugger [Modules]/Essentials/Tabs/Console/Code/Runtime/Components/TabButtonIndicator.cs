using KDebugger.Workflow;
using TMPro;
using UnityEngine;

namespace KDebugger.Tabs.Console.Components
{
    public sealed class TabButtonIndicator : DebugBehaviour
    {
        [SerializeField] private TextMeshProUGUI _info;
        [SerializeField] private TextMeshProUGUI _warn;
        [SerializeField] private TextMeshProUGUI _error;

        public void SetData(string info, string warn, string error)
        {
            _info.SetText(info);
            _warn.SetText(warn);
            _error.SetText(error);
        }
    }
}