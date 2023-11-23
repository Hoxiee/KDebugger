using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace KDebugger.Tabs.SystemData.Block
{
    public sealed class LabelBlock : DebugBlock
    {
        [SerializeField] private TextMeshProUGUI _title;

        [PublicAPI]
        public void Setup(string label, int sortIndex = -1)
        {
            SortIndex = sortIndex;
            
            _title.SetText(label);
        }
    }
}