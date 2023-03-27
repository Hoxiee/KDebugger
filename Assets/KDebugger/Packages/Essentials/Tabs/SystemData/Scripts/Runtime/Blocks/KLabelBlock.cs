using TMPro;
using UnityEngine;

namespace KDebugger.Packages.Essentials.Tabs.SystemData.Blocks
{
    public sealed class KLabelBlock : KBlockBase
    {
        [SerializeField] private TextMeshProUGUI _title;

        public void Setup(string label, int sortIndex = -1)
        {
            SortIndex = sortIndex;
            
            _title.SetText(label);
        }
    }
}