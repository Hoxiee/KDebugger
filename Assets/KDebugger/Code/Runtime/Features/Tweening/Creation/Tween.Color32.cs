using System.Runtime.CompilerServices;
using KDebugger.Tweening.Helpers;
using UnityEngine;

namespace KDebugger.Tweening
{
    internal static partial class Tween
    {
        [MethodImpl(256)]
        public static TweenBuilder<Color32> CreateTween(Color32 from, Color32 to, float duration)
        {
            return TweenBuilder<Color32>.Create(from, to, duration, LerpFunction.Color32);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Color32> CreateTween(Color32 to, float duration)
        {
            return TweenBuilder<Color32>.Create(default, to, duration, LerpFunction.Color32);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Color32> CreateTween(this MonoBehaviour owner, Color32 from, Color32 to, float duration)
        {
            return TweenBuilder<Color32>.Create(owner, from, to, duration, LerpFunction.Color32);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Color32> CreateTween(this MonoBehaviour owner, Color32 to, float duration)
        {
            return TweenBuilder<Color32>.Create(owner, default, to, duration, LerpFunction.Color32);
        }
    }
}