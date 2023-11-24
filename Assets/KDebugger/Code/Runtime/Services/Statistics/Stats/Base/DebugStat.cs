using System;
using UnityEngine;

namespace KDebugger.Services.Statistics.Stats.Base
{
    public abstract class DebugStat
    {
        protected abstract float PollingTime { get; }
        
        protected float ElapsedTime { get; private set; }
        
        public event Action ValueUpdated;
        
        public void Update()
        {
            OnFrameUpdate();
            
            ElapsedTime += Time.unscaledDeltaTime;
            
            if (ElapsedTime >= PollingTime)
            {
                OnPolling();

                ElapsedTime -= PollingTime;
            
                ValueUpdated?.Invoke();
            }
        }
        
        protected abstract void OnFrameUpdate();
        protected abstract void OnPolling();
    }
}