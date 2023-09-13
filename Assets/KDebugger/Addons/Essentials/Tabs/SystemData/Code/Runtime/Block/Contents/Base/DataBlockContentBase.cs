using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Tabs.SystemData.Block.Contents.Base
{
    public abstract class DataBlockContentBase : DebugBehaviour
    {
        public float RefreshTime { get; set; } = -1;
        
        protected float ElapsedTime { get; private set; }
        
        internal override void OnTick()
        {
            if (RefreshTime < 0) return;

            if (RefreshTime == 0)
            {
                Refresh();

                return;
            }

            ElapsedTime += Time.unscaledDeltaTime;

            if (ElapsedTime >= RefreshTime)
            {
                ElapsedTime -= RefreshTime;

                Refresh();
            }
        }
        
        public abstract void Refresh();
        public abstract void OnAttachToScreen(DataBlockContentBase attachedBlock);
    }
}