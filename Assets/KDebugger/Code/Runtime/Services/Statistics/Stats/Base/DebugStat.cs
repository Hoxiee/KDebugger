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
            if (PollingTime > 0)
            {
                ElapsedTime += Time.unscaledDeltaTime;
            }
            
            OnFrameUpdate();
            
            if (ElapsedTime >= PollingTime)
            {
                ElapsedTime -= PollingTime;

                OnPollingUpdate();
            
                ValueUpdated?.Invoke();
            }
        }
        
        protected abstract void OnFrameUpdate();
        protected abstract void OnPollingUpdate();
    }
}