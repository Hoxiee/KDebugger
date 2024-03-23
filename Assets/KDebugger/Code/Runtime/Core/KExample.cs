using System;
using KDebugger.Workflow;
using UnityEngine.Scripting;

namespace KDebugger.Core
{
    [Preserve]
    public abstract class KExample : DebugBehaviour, IDisposable
    {
        public bool Initialized { get; private set; }
        
        public abstract void Setup();
        public abstract void Dispose();
        
        protected override void Awaked()
        {
            Setup();
            
            // try
            // {
            //     Setup();
            // }
            // catch (Exception)
            // {
            //     Destroy(this);
            // }
            
            Initialized = true;
        }
        
        protected override void Destroyed()
        {
            if (!Initialized) return;

            try
            {
                Dispose();
            }
            catch
            {
                // ignored
            }
        }
    }
}