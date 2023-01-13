using System;
using UnityEngine;

namespace KDebugger.Extra
{
    public sealed class KFrameRateCounter : KMonoBehaviour
    {
        private static KFrameRateCounter _instance;

        public static event Action<int> FrameRateUpdated;

        private static float _pollingTime;
        private static float _elapsedTime;
        private static int _frameCount;
        private static int _prevFrameCount;

        public static int Value => _prevFrameCount;

        private void Awake()
        {
            if (_instance)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            _pollingTime = KDebug.Settings.Extra.FpsCounterPollingTime;
        }

        private void Update()
        {
            _elapsedTime += Time.unscaledDeltaTime;
            _frameCount++;

            if (_elapsedTime >= _pollingTime)
            {
                var frameRate = Mathf.RoundToInt(_frameCount / _elapsedTime);

                _prevFrameCount = frameRate;
                _elapsedTime -= _pollingTime;
                _frameCount = 0;

                FrameRateUpdated?.Invoke(frameRate);
            }
        }

        public static string GetFormattedValue(bool onlyFps = true, bool fillValue = true)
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