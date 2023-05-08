using System.Collections.Generic;
using KDebugger.Workflow;

namespace KDebugger.Services.TabSystem
{
    public sealed class TabController : DebugBehaviour
    {
        private readonly List<DebugTab> _tabs = new List<DebugTab>();
    }
}