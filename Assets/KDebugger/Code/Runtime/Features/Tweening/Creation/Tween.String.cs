using System.Runtime.CompilerServices;
using KDebugger.Tweening.Helpers;
using UnityEngine;

namespace KDebugger.Tweening
{
    internal static partial class Tween
    {
        [MethodImpl(256)]
        public static TweenBuilder<string> CreateTween(string from, string to, float duration)
        {
            return TweenBuilder<string>.Create(from, to, duration, LerpFunction.String);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<string> CreateTween(string to, float duration)
        {
            return TweenBuilder<string>.Create(default, to, duration, LerpFunction.String);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<string> CreateTween(this MonoBehaviour owner, string from, string to, float duration)
        {
            return TweenBuilder<string>.Create(owner, from, to, duration, LerpFunction.String);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<string> CreateTween(this MonoBehaviour owner, string to, float duration)
        {
            return TweenBuilder<string>.Create(owner, default, to, duration, LerpFunction.String);
        }
    }
}