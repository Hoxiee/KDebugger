using System.Runtime.CompilerServices;
using KDebugger.Tweening.Helpers;
using UnityEngine;

namespace KDebugger.Tweening
{
    internal static partial class Tween
    {
        [MethodImpl(256)]
        public static TweenBuilder<int> CreateTween(int from, int to, float duration)
        {
            return TweenBuilder<int>.Create(from, to, duration, LerpFunction.Int);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<int> CreateTween(int to, float duration)
        {
            return TweenBuilder<int>.Create(default, to, duration, LerpFunction.Int);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<int> CreateTween(this MonoBehaviour owner, int from, int to, float duration)
        {
            return TweenBuilder<int>.Create(owner, from, to, duration, LerpFunction.Int);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<int> CreateTween(this MonoBehaviour owner, int to, float duration)
        {
            return TweenBuilder<int>.Create(owner, default, to, duration, LerpFunction.Int);
        }
    }
}