using UnityEngine;

namespace KDebugger.Packages.Essentials.Tabs.SystemData.Blocks
{
    [DisallowMultipleComponent]
    public abstract class KBlockBase : KMonoBehaviour
    {
        public int SortIndex { get; protected set; }
    }
}