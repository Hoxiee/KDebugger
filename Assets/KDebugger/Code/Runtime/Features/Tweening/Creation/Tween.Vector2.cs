using System.Runtime.CompilerServices;
using KDebugger.Tweening.Helpers;
using UnityEngine;

namespace KDebugger.Tweening
{
    internal static partial class Tween
    {
        [MethodImpl(256)]
        public static TweenBuilder<Vector2> CreateTween(Vector2 from, Vector2 to, float duration)
        {
            return TweenBuilder<Vector2>.Create(from, to, duration, LerpFunction.Vector2);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector2> CreateTween(Vector2 to, float duration)
        {
            return TweenBuilder<Vector2>.Create(default, to, duration, LerpFunction.Vector2);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector2> CreateTween(this MonoBehaviour owner, Vector2 from, Vector2 to, float duration)
        {
            return TweenBuilder<Vector2>.Create(owner, from, to, duration, LerpFunction.Vector2);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector2> CreateTween(this MonoBehaviour owner, Vector2 to, float duration)
        {
            return TweenBuilder<Vector2>.Create(owner, default, to, duration, LerpFunction.Vector2);
        }
    }
}