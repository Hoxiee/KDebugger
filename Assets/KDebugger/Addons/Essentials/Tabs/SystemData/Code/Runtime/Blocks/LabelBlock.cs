using KDebugger.Addons.Essentials.Tabs.SystemData.Blocks.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Addons.Essentials.Tabs.SystemData.Blocks
{
    public sealed class LabelBlock : DebugBlock
    {
        [SerializeField] private TextMeshProUGUI _title;

        public void Setup(string label, int sortIndex = -1)
        {
            SortIndex = sortIndex;
            
            _title.SetText(label);
        }
    }
}