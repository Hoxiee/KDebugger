using System.Runtime.CompilerServices;
using KDebugger.Tweening.Helpers;
using UnityEngine;

namespace KDebugger.Tweening
{
    internal static partial class Tween
    {
        [MethodImpl(256)]
        public static TweenBuilder<Vector3> CreateTween(Vector3 from, Vector3 to, float duration)
        {
            return TweenBuilder<Vector3>.Create(from, to, duration, LerpFunction.Vector3);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector3> CreateTween(Vector3 to, float duration)
        {
            return TweenBuilder<Vector3>.Create(default, to, duration, LerpFunction.Vector3);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector3> CreateTween(this MonoBehaviour owner, Vector3 from, Vector3 to, float duration)
        {
            return TweenBuilder<Vector3>.Create(owner, from, to, duration, LerpFunction.Vector3);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector3> CreateTween(this MonoBehaviour owner, Vector3 to, float duration)
        {
            return TweenBuilder<Vector3>.Create(owner, default, to, duration, LerpFunction.Vector3);
        }
    }
}