using System;
using UnityEngine;

namespace ShizoGames.Tweening
{
    [Serializable]
    public class RectTransformAnchoredPositionTween : ShizoTween<Vector2, RectTransform>
    {
        internal RectTransformAnchoredPositionTween() { }
        public RectTransformAnchoredPositionTween(RectTransform target, Vector2 to, float duration) : base(target, to, duration) { }
        public RectTransformAnchoredPositionTween(GameObject target, Vector2 to, float duration) : base(target, to, duration) { }
        public RectTransformAnchoredPositionTween(Vector2 to, float duration) : base(to, duration) { }

        protected override Vector2 GetValue() => Component.anchoredPosition;
        protected override void ApplyValue(Vector2 value) => Component.anchoredPosition = value;
        protected override Vector2 Lerp(Vector2 from, Vector2 to, float easedT) => Vector2.Lerp(from, to, easedT);
    }
    
    [Serializable]
    public class RectTransformAnchoredPositionXTween : ShizoTween<float, RectTransform>
    {
        internal RectTransformAnchoredPositionXTween() { }
        public RectTransformAnchoredPositionXTween(RectTransform target, float to, float duration) : base(target, to, duration) { }
        public RectTransformAnchoredPositionXTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        public RectTransformAnchoredPositionXTween(float to, float duration) : base(to, duration) { }
        
        private Vector2 _cache;

        protected override float GetValue() => Component.anchoredPosition.x;

        protected override void ApplyValue(float value)
        {
            _cache = Component.anchoredPosition;
            _cache.x = value;
            Component.anchoredPosition = _cache;
        }
        
        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }
    
    [Serializable]
    public class RectTransformAnchoredPositionYTween : ShizoTween<float, RectTransform>
    {
        internal RectTransformAnchoredPositionYTween() { }
        public RectTransformAnchoredPositionYTween(RectTransform target, float to, float duration) : base(target, to, duration) { }
        public RectTransformAnchoredPositionYTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        public RectTransformAnchoredPositionYTween(float to, float duration) : base(to, duration) { }
        
        private Vector2 _cache;
        
        protected override float GetValue() => Component.anchoredPosition.x;
        
        protected override void ApplyValue(float value)
        {
            _cache = Component.anchoredPosition;
            _cache.y = value;
            Component.anchoredPosition = _cache;
        }

        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }

#if !SHIZO_TWEEN_DISABLE_EXTENSIONS
    internal static partial class ShizoTweenExtensions
    {
        // RectTransform Anchored Position
        public static RectTransformAnchoredPositionTween TweenAnchoredPosition(this Component self, Vector2 to, float duration) => 
            new RectTransformAnchoredPositionTween(self.gameObject, to, duration);

        public static RectTransformAnchoredPositionTween TweenAnchoredPosition(this GameObject self, Vector2 to, float duration) => 
            new RectTransformAnchoredPositionTween(self, to, duration);

        public static RectTransformAnchoredPositionTween TweenAnchoredPosition(this RectTransform self, Vector2 to, float duration) => 
            new RectTransformAnchoredPositionTween(self, to, duration);
        
        // RectTransform Anchored Position X
        public static RectTransformAnchoredPositionXTween TweenAnchoredPositionX(this Component self, float to, float duration) => 
            new RectTransformAnchoredPositionXTween(self.gameObject, to, duration);
        
        public static RectTransformAnchoredPositionXTween TweenAnchoredPositionX(this GameObject self, float to, float duration) => 
            new RectTransformAnchoredPositionXTween(self, to, duration);
        
        public static RectTransformAnchoredPositionXTween TweenAnchoredPositionX(this RectTransform self, float to, float duration) => 
            new RectTransformAnchoredPositionXTween(self, to, duration);
        
        // RectTransform Anchored Position Y
        public static RectTransformAnchoredPositionYTween TweenAnchoredPositionY(this Component self, float to, float duration) => 
            new RectTransformAnchoredPositionYTween(self.gameObject, to, duration);
        
        public static RectTransformAnchoredPositionYTween TweenAnchoredPositionY(this GameObject self, float to, float duration) => 
            new RectTransformAnchoredPositionYTween(self, to, duration);
        
        public static RectTransformAnchoredPositionYTween TweenAnchoredPositionY(this RectTransform self, float to, float duration) => 
            new RectTransformAnchoredPositionYTween(self, to, duration);
    }
#endif
}