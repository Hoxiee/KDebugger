using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Settings;
using KDebugger.Services.Statistics.Stats.Base;
using UnityEngine;

namespace KDebugger.Services.Statistics.Stats
{
    public sealed class FpsCounterStat : DebugStat
    {
        protected override float PollingTime => _settings.Other.FpsCounterPollingTime;
        
        [Resolve] private KSettings _settings;
        
        private int _frameCount;
        private int _prevFrameCount;
        
        public int Value => _prevFrameCount;
        
        protected override void OnFrameUpdate()
        {
            _frameCount++;
        }
        
        protected override void OnPolling()
        {
            var frameRate = Mathf.RoundToInt(_frameCount / ElapsedTime);

            Debug.LogWarning(ElapsedTime);
            
            _prevFrameCount = frameRate;
            _frameCount = 0;
        }
        
        public string GetFormattedValue(bool onlyFps = true, bool fillValue = true)
        {
            return FormatFrameRate(_prevFrameCount, onlyFps, fillValue);
        }
        
        public static string FormatFrameRate(int frameRate, bool onlyFps = true, bool fillValue = true)
        {
            var color = "FFFFFF";
            if (fillValue)
            {
                if (frameRate > 54)
                {
                    color = "00FF00";
                }
                else if (frameRate < 54 && frameRate > 27)
                {
                    color = "FFFF00";
                }
                else if (frameRate < 27)
                {
                    color = "FF0000";
                }
            }
            
            if (onlyFps)
            {
                return $"<color=#{color}>{frameRate.ToString()}</color>";
            }
            
            return fillValue 
                ? $"FPS: <color=#{color}>{frameRate.ToString()}</color>" 
                : $"FPS: {frameRate.ToString()}";
        }
    }
}