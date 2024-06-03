using System;
using UnityEngine;

namespace ShizoGames.Tweening
{
    [Serializable]
    public class CanvasGroupAlphaTween : ShizoTween<float, CanvasGroup>
    {
        internal CanvasGroupAlphaTween() { }
        public CanvasGroupAlphaTween(float to, float duration) : base(to, duration) { }
        public CanvasGroupAlphaTween(CanvasGroup target, float to, float duration) : base(target, to, duration) { }
        public CanvasGroupAlphaTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        
        protected override float GetValue() => Component.alpha;
        protected override void ApplyValue(float value) => Component.alpha = value;
        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }

#if !SHIZO_TWEEN_DISABLE_EXTENSIONS
    internal static partial class ShizoTweenExtensions
    {
        // Canvas Group Alpha
        public static CanvasGroupAlphaTween TweenCanvasGroupAlpha(this Component self, float to, float duration) => 
            new CanvasGroupAlphaTween(self.gameObject, to, duration);
        
        public static CanvasGroupAlphaTween TweenCanvasGroupAlpha(this GameObject self, float to, float duration) => 
            new CanvasGroupAlphaTween(self, to, duration);
        
        public static CanvasGroupAlphaTween TweenCanvasGroupAlpha(this CanvasGroup self, float to, float duration) => 
            new CanvasGroupAlphaTween(self, to, duration);
    }
#endif
}