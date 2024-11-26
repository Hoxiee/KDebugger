using System.Runtime.CompilerServices;
using KDebugger.Tweening.Helpers;
using UnityEngine;

namespace KDebugger.Tweening
{
    internal static partial class Tween
    {
        [MethodImpl(256)]
        public static TweenBuilder<float> CreateTween(float from, float to, float duration)
        {
            return TweenBuilder<float>.Create(from, to, duration, LerpFunction.Float);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<float> CreateTween(float to, float duration)
        {
            return TweenBuilder<float>.Create(default, to, duration, LerpFunction.Float);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<float> CreateTween(this MonoBehaviour owner, float from, float to, float duration)
        {
            return TweenBuilder<float>.Create(owner, from, to, duration, LerpFunction.Float);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<float> CreateTween(this MonoBehaviour owner, float to, float duration)
        {
            return TweenBuilder<float>.Create(owner, default, to, duration, LerpFunction.Float);
        }
    }
}