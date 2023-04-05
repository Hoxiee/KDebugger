using KDebugger.Workflow;

namespace KDebugger.Core
{
    public abstract class KExample : DebugBehaviour
    {
        public abstract void Init();
        
        protected virtual void OnDestroy()
        {
        }
    }
}