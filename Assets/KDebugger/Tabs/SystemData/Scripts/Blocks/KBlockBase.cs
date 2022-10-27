using UnityEngine;

namespace KDebugger.Tabs.SystemData.Blocks
{
    [DisallowMultipleComponent]
    public abstract class KBlockBase : MonoBehaviour
    {
        public int SortIndex { get; protected set; }
    }
}