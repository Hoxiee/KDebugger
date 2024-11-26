using System.Runtime.CompilerServices;
using KDebugger.Tweening.Helpers;
using UnityEngine;

namespace KDebugger.Tweening
{
    internal static partial class Tween
    {
        [MethodImpl(256)]
        public static TweenBuilder<Vector4> CreateTween(Vector4 from, Vector4 to, float duration)
        {
            return TweenBuilder<Vector4>.Create(from, to, duration, LerpFunction.Vector4);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector4> CreateTween(Vector4 to, float duration)
        {
            return TweenBuilder<Vector4>.Create(default, to, duration, LerpFunction.Vector4);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector4> CreateTween(this MonoBehaviour owner, Vector4 from, Vector4 to, float duration)
        {
            return TweenBuilder<Vector4>.Create(owner, from, to, duration, LerpFunction.Vector4);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector4> CreateTween(this MonoBehaviour owner, Vector4 to, float duration)
        {
            return TweenBuilder<Vector4>.Create(owner, default, to, duration, LerpFunction.Vector4);
        }
    }
}