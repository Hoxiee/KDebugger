using System.Runtime.CompilerServices;
using KDebugger.Tweening.Helpers;
using UnityEngine;

namespace KDebugger.Tweening
{
    internal static partial class Tween
    {
        [MethodImpl(256)]
        public static TweenBuilder<Color> CreateTween(Color from, Color to, float duration)
        {
            return TweenBuilder<Color>.Create(from, to, duration, LerpFunction.Color);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Color> CreateTween(Color to, float duration)
        {
            return TweenBuilder<Color>.Create(default, to, duration, LerpFunction.Color);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Color> CreateTween(this MonoBehaviour owner, Color from, Color to, float duration)
        {
            return TweenBuilder<Color>.Create(owner, from, to, duration, LerpFunction.Color);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Color> CreateTween(this MonoBehaviour owner, Color to, float duration)
        {
            return TweenBuilder<Color>.Create(owner, default, to, duration, LerpFunction.Color);
        }
    }
}