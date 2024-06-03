using System;
using UnityEngine;

namespace ShizoGames.Tweening
{
    [Serializable]
    public class RectTransformSizeDeltaTween : ShizoTween<Vector2, RectTransform>
    {
        internal RectTransformSizeDeltaTween() { }
        public RectTransformSizeDeltaTween(RectTransform target, Vector2 to, float duration) : base(target, to, duration) { }
        public RectTransformSizeDeltaTween(GameObject target, Vector2 to, float duration) : base(target, to, duration) { }
        public RectTransformSizeDeltaTween(Vector2 to, float duration) : base(to, duration) { }
        
        protected override Vector2 GetValue() => Component.sizeDelta;
        protected override void ApplyValue(Vector2 value) => Component.sizeDelta = value;
        protected override Vector2 Lerp(Vector2 from, Vector2 to, float easedT) => Vector2.Lerp(from, to, easedT);
    }
    
    [Serializable]
    public class RectTransformSizeDeltaXTween : ShizoTween<float, RectTransform>
    {
        internal RectTransformSizeDeltaXTween() { }
        public RectTransformSizeDeltaXTween(RectTransform target, float to, float duration) : base(target, to, duration) { }
        public RectTransformSizeDeltaXTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        public RectTransformSizeDeltaXTween(float to, float duration) : base(to, duration) { }
        
        private Vector2 _cache;
        
        protected override float GetValue() => Component.sizeDelta.x;
        
        protected override void ApplyValue(float value)
        {
            _cache = Component.sizeDelta;
            _cache.x = value;
            Component.sizeDelta = _cache;
        }
        
        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }
    
    [Serializable]
    public class RectTransformSizeDeltaYTween : ShizoTween<float, RectTransform>
    {
        internal RectTransformSizeDeltaYTween() { }
        public RectTransformSizeDeltaYTween(RectTransform target, float to, float duration) : base(target, to, duration) { }
        public RectTransformSizeDeltaYTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        public RectTransformSizeDeltaYTween(float to, float duration) : base(to, duration) { }
        
        private Vector2 _cache;

        protected override float GetValue() => Component.sizeDelta.y;
        
        protected override void ApplyValue(float value)
        {
            _cache = Component.sizeDelta;
            _cache.y = value;
            Component.sizeDelta = _cache;
        }

        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }
    
#if !SHIZO_TWEEN_DISABLE_EXTENSIONS
    internal static partial class ShizoTweenExtensions
    {
        // RectTransform SizeDelta
        public static RectTransformSizeDeltaTween TweenSizeDelta(this Component self, Vector2 to, float duration) => 
            new RectTransformSizeDeltaTween(self.gameObject, to, duration);

        public static RectTransformSizeDeltaTween TweenSizeDelta(this GameObject self, Vector2 to, float duration) => 
            new RectTransformSizeDeltaTween(self, to, duration);

        public static RectTransformSizeDeltaTween TweenSizeDelta(this RectTransform self, Vector2 to, float duration) => 
            new RectTransformSizeDeltaTween(self, to, duration);
        
        // RectTransform SizeDelta X
        public static RectTransformAnchoredPositionXTween TweenSizeDeltaX(this Component self, float to, float duration) => 
            new RectTransformAnchoredPositionXTween(self.gameObject, to, duration);
        
        public static RectTransformAnchoredPositionXTween TweenSizeDeltaX(this GameObject self, float to, float duration) => 
            new RectTransformAnchoredPositionXTween(self, to, duration);
        
        public static RectTransformAnchoredPositionXTween TweenSizeDeltaX(this RectTransform self, float to, float duration) => 
            new RectTransformAnchoredPositionXTween(self, to, duration);
        
        // RectTransform SizeDelta Y
        public static RectTransformAnchoredPositionYTween TweenSizeDeltaY(this Component self, float to, float duration) => 
            new RectTransformAnchoredPositionYTween(self.gameObject, to, duration);
        
        public static RectTransformAnchoredPositionYTween TweenSizeDeltaY(this GameObject self, float to, float duration) => 
            new RectTransformAnchoredPositionYTween(self, to, duration);
        
        public static RectTransformAnchoredPositionYTween TweenSizeDeltaY(this RectTransform self, float to, float duration) => 
            new RectTransformAnchoredPositionYTween(self, to, duration);
    }
#endif
}