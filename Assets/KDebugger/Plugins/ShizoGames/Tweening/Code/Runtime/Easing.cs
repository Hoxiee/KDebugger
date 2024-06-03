using System;
using JetBrains.Annotations;
using UnityEngine;

namespace ShizoGames.Tweening
{
    [PublicAPI]
    public enum Ease
    {
        Linear,
        InQuad,
        OutQuad,
        InOutQuad,
        InCubic,
        OutCubic,
        InOutCubic,
        InQuart,
        OutQuart,
        InOutQuart,
        InQuint,
        OutQuint,
        InOutQuint,
        InSine,
        OutSine,
        InOutSine,
        InExpo,
        OutExpo,
        InOutExpo,
        InCirc,
        OutCirc,
        InOutCirc,
        InBack,
        OutBack,
        InOutBack,
        InElastic,
        OutElastic,
        InOutElastic,
        InBounce,
        OutBounce,
        InOutBounce,
    }

    public enum EaseIn
    {
        
    }

    public enum EaseOut
    {
        
    }
    
    [PublicAPI]
    public static class Easing
    {
        public static Func<float, float> GetFunction(Ease ease)
        {
            switch (ease)
            {
                case Ease.Linear:           return Linear;
                case Ease.InQuad:           return EaseInQuad;
                case Ease.OutQuad:          return EaseOutQuad;
                case Ease.InOutQuad:        return EaseInOutQuad;
                case Ease.InCubic:          return EaseInCubic;
                case Ease.OutCubic:         return EaseOutCubic;
                case Ease.InOutCubic:       return EaseInOutCubic;
                case Ease.InQuart:          return EaseInQuart;
                case Ease.OutQuart:         return EaseOutQuart;
                case Ease.InOutQuart:       return EaseInOutQuart;
                case Ease.InQuint:          return EaseInQuint;
                case Ease.OutQuint:         return EaseOutQuint;
                case Ease.InOutQuint:       return EaseInOutQuint;
                case Ease.InSine:           return EaseInSine;
                case Ease.OutSine:          return EaseOutSine;
                case Ease.InOutSine:        return EaseInOutSine;
                case Ease.InExpo:           return EaseInExpo;
                case Ease.OutExpo:          return EaseOutExpo;
                case Ease.InOutExpo:        return EaseInOutExpo;
                case Ease.InCirc:           return EaseInCirc;
                case Ease.OutCirc:          return EaseOutCirc;
                case Ease.InOutCirc:        return EaseInOutCirc;
                case Ease.InBack:           return EaseInBack;
                case Ease.OutBack:          return EaseOutBack;
                case Ease.InOutBack:        return EaseInOutBack;
                case Ease.InElastic:        return EaseInElastic;
                case Ease.OutElastic:       return EaseOutElastic;
                case Ease.InOutElastic:     return EaseInOutElastic;
                case Ease.InBounce:         return EaseInBounce;
                case Ease.OutBounce:        return EaseOutBounce;
                case Ease.InOutBounce:      return EaseInOutBounce;
                default:                    return Linear;
            }
        }
        
        public static Func<float, float> GetFunction(EaseIn e1, EaseOut e2)
        {
            // switch (ease)
            // {
            //     case Ease.Linear:           return Linear;
            //     case Ease.InQuad:           return EaseInQuad;
            //     case Ease.OutQuad:          return EaseOutQuad;
            //     case Ease.InOutQuad:        return EaseInOutQuad;
            //     case Ease.InCubic:          return EaseInCubic;
            //     case Ease.OutCubic:         return EaseOutCubic;
            //     case Ease.InOutCubic:       return EaseInOutCubic;
            //     case Ease.InQuart:          return EaseInQuart;
            //     case Ease.OutQuart:         return EaseOutQuart;
            //     case Ease.InOutQuart:       return EaseInOutQuart;
            //     case Ease.InQuint:          return EaseInQuint;
            //     case Ease.OutQuint:         return EaseOutQuint;
            //     case Ease.InOutQuint:       return EaseInOutQuint;
            //     case Ease.InSine:           return EaseInSine;
            //     case Ease.OutSine:          return EaseOutSine;
            //     case Ease.InOutSine:        return EaseInOutSine;
            //     case Ease.InExpo:           return EaseInExpo;
            //     case Ease.OutExpo:          return EaseOutExpo;
            //     case Ease.InOutExpo:        return EaseInOutExpo;
            //     case Ease.InCirc:           return EaseInCirc;
            //     case Ease.OutCirc:          return EaseOutCirc;
            //     case Ease.InOutCirc:        return EaseInOutCirc;
            //     case Ease.InBack:           return EaseInBack;
            //     case Ease.OutBack:          return EaseOutBack;
            //     case Ease.InOutBack:        return EaseInOutBack;
            //     case Ease.InElastic:        return EaseInElastic;
            //     case Ease.OutElastic:       return EaseOutElastic;
            //     case Ease.InOutElastic:     return EaseInOutElastic;
            //     case Ease.InBounce:         return EaseInBounce;
            //     case Ease.OutBounce:        return EaseOutBounce;
            //     case Ease.InOutBounce:      return EaseInOutBounce;
            //     default:                    return Linear;
            // }

            return null;
        }
        
        public static float Linear(float t) => t;

        public static float EaseInQuad(float t) => t * t;
        public static float EaseOutQuad(float t) => t * (2 - t);
        public static float EaseInOutQuad(float t) => t < 0.5f ? 2 * t * t : -1 + (4 - 2 * t) * t;

        public static float EaseInCubic(float t) => t * t * t;
        public static float EaseOutCubic(float t) => --t * t * t + 1;
        public static float EaseInOutCubic(float t) => t < 0.5f ? 4 * t * t * t : (t - 1) * (2 * t - 2) * (2 * t - 2) + 1;

        public static float EaseInQuart(float t) => t * t * t * t;
        public static float EaseOutQuart(float t) => 1 - --t * t * t * t;
        public static float EaseInOutQuart(float t) => t < 0.5f ? 8 * t * t * t * t : 1 - 8 * --t * t * t * t;

        public static float EaseInQuint(float t) => t * t * t * t * t;
        public static float EaseOutQuint(float t) => 1 + --t * t * t * t * t;
        public static float EaseInOutQuint(float t) => t < 0.5f ? 16 * t * t * t * t * t : 1 + 16 * --t * t * t * t * t;

        public static float EaseInSine(float t) => 1 - Mathf.Cos(t * Mathf.PI / 2);
        public static float EaseOutSine(float t) => Mathf.Sin(t * Mathf.PI / 2);
        public static float EaseInOutSine(float t) => -(Mathf.Cos(Mathf.PI * t) - 1) / 2;

        public static float EaseInExpo(float t) => Mathf.Approximately(t, 0f) ? 0f : Mathf.Pow(2, 10 * (t - 1));
        public static float EaseOutExpo(float t) => Mathf.Approximately(t, 1f) ? 1f : 1 - Mathf.Pow(2, -10 * t);
        public static float EaseInOutExpo(float t)
        {
            if (Mathf.Approximately(t, 0f)) return 0f;
            if (Mathf.Approximately(t, 1f)) return 1f;
            return t < 0.5f ? Mathf.Pow(2, 20 * t - 10) / 2 : (2 - Mathf.Pow(2, -20 * t + 10)) / 2;
        }

        public static float EaseInCirc(float t) => 1 - Mathf.Sqrt(1 - t * t);
        public static float EaseOutCirc(float t) => Mathf.Sqrt(1 - --t * t);
        public static float EaseInOutCirc(float t) => t < 0.5f ? (1 - Mathf.Sqrt(1 - 4 * t * t)) / 2 : (Mathf.Sqrt(1 - (t * 2 - 2) * (t * 2 - 2)) + 1) / 2;
        
        public static float EaseInBack(float t) => EaseInBack(t, 1.70158f);
        public static float EaseInBack(float t, float s) => t * t * ((s + 1) * t - s);
        
        public static float EaseOutBack(float t) => EaseOutBack(t, 1.70158f);
        public static float EaseOutBack(float t, float s) => --t * t * ((s + 1) * t + s) + 1;
        
        public static float EaseInOutBack(float t) => EaseInOutBack(t, 1.70158f);
        public static float EaseInOutBack(float t, float s)
        {
            s *= 1.525f;
            return t < 0.5f
                ? t * 2 * t * t * ((s + 1) * t * 2 - s) / 2
                : ((t * 2 - 2) * (t * 2 - 2) * ((s + 1) * (t * 2 - 2) + s) + 2) / 2;
        }

        public static float EaseInElastic(float t) => EaseInElastic(t, 1f);
        public static float EaseInElastic(float t, float amplitude, float period = 0.3f)
        {
            if (Mathf.Approximately(t, 0f)) return 0f;
            if (Mathf.Approximately(t, 1f)) return 1f;
            return -amplitude * Mathf.Pow(2, 10 * (t - 1)) * Mathf.Sin((t - 1.1f) * 2 * Mathf.PI / period);
        }

        public static float EaseOutElastic(float t) => EaseOutElastic(t, 1f);
        public static float EaseOutElastic(float t, float amplitude, float period = 0.3f)
        {
            if (Mathf.Approximately(t, 0f)) return 0f;
            if (Mathf.Approximately(t, 1f)) return 1f;
            return amplitude * Mathf.Pow(2, -10 * t) * Mathf.Sin((t - 0.1f) * 2 * Mathf.PI / period) + 1;
        }

        public static float EaseInOutElastic(float t) => EaseInOutElastic(t, 1f);
        public static float EaseInOutElastic(float t, float amplitude, float period = 0.45f)
        {
            if (Mathf.Approximately(t, 0f)) return 0f;
            if (Mathf.Approximately(t, 1f)) return 1f;
            if (t < 0.5f) 
                return -(amplitude * Mathf.Pow(2, 20 * t - 10) * Mathf.Sin((20 * t - 11.125f) * 2 * Mathf.PI / period)) / 2;
            return amplitude * Mathf.Pow(2, -20 * t + 10) * Mathf.Sin((20 * t - 11.125f) * 2 * Mathf.PI / period) / 2 + 1;
        }
        
        public static float EaseInBounce(float t) => 1 - EaseOutBounce(1 - t);
        public static float EaseOutBounce(float t)
        {
            const float n1 = 7.5625f;
            const float d1 = 2.75f;
            if (t < 1 / d1) return n1 * t * t;
            if (t < 2 / d1) return n1 * (t -= 1.5f / d1) * t + 0.75f;
            if (t < 2.5 / d1) return n1 * (t -= 2.25f / d1) * t + 0.9375f;
            return n1 * (t -= 2.625f / d1) * t + 0.984375f;
        }
        
        public static float EaseInOutBounce(float t) => t < 0.5f 
            ? (1 - EaseOutBounce(1 - 2 * t)) / 2 
            : (1 + EaseOutBounce(2 * t - 1)) / 2;
    }
}