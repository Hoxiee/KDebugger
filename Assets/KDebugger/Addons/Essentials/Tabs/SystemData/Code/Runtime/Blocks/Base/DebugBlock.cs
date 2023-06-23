using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Addons.Essentials.Tabs.SystemData.Blocks.Base
{
    [DisallowMultipleComponent]
    public abstract class DebugBlock : DebugBehaviourUI
    {
        public int SortIndex { get; protected set; }
    }
}