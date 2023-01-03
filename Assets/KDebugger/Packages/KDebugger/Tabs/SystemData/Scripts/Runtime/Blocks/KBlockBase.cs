using UnityEngine;

namespace KDebugger.Packages.KDebugger.Tabs.SystemData.Blocks
{
    [DisallowMultipleComponent]
    public abstract class KBlockBase : KMonoBehaviour
    {
        public int SortIndex { get; protected set; }
    }
}