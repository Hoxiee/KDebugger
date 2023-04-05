using System.Collections.Generic;
using KDebugger.Workflow;

namespace KDebugger.Core.Services.TabSystem
{
    public sealed class TabController : DebugBehaviour
    {
        private readonly List<TabBase> _tabs = new List<TabBase>();
    }
}