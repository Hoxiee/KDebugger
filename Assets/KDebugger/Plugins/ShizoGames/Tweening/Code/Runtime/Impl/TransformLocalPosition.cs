using System;
using UnityEngine;

namespace ShizoGames.Tweening
{
    [Serializable]
    public class LocalPositionTween : ShizoTween<Vector3, Transform>
    {
        internal LocalPositionTween() { }
        public LocalPositionTween(Transform target, Vector3 to, float duration) : base(target, to, duration) { }
        public LocalPositionTween(GameObject target, Vector3 to, float duration) : base(target, to, duration) { }
        public LocalPositionTween(Vector3 to, float duration) : base(to, duration) { }
        
        protected override Vector3 GetValue() => Component.localPosition;
        protected override void ApplyValue(Vector3 value) => Component.localPosition = value;
        protected override Vector3 Lerp(Vector3 from, Vector3 to, float easedT) => Vector3.Lerp(from, to, easedT);
    }
    
    [Serializable]
    public class LocalPositionXTween : ShizoTween<float, Transform>
    {
        internal LocalPositionXTween() { }
        public LocalPositionXTween(Transform target, float to, float duration) : base(target, to, duration) { }
        public LocalPositionXTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        public LocalPositionXTween(float to, float duration) : base(to, duration) { }
        
        private Vector3 _cache;
        
        protected override float GetValue() => Component.localPosition.x;
        
        protected override void ApplyValue(float value)
        {
            _cache = Component.localPosition;
            _cache.x = value;
            Component.localPosition = _cache;
        }
        
        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }
    
    [Serializable]
    public class LocalPositionYTween : ShizoTween<float, Transform>
    {
        internal LocalPositionYTween() { }
        public LocalPositionYTween(Transform target, float to, float duration) : base(target, to, duration) { }
        public LocalPositionYTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        public LocalPositionYTween(float to, float duration) : base(to, duration) { }
        
        private Vector3 _cache;
        
        protected override float GetValue() => Component.localPosition.y;
        
        protected override void ApplyValue(float value)
        {
            _cache = Component.localPosition;
            _cache.y = value;
            Component.localPosition = _cache;
        }
        
        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }
    
    [Serializable]
    public class LocalPositionZTween : ShizoTween<float, Transform>
    {
        internal LocalPositionZTween() { }
        public LocalPositionZTween(Transform target, float to, float duration) : base(target, to, duration) { }
        public LocalPositionZTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        public LocalPositionZTween(float to, float duration) : base(to, duration) { }
        
        private Vector3 _cache;
        
        protected override float GetValue() => Component.localPosition.z;
        
        protected override void ApplyValue(float value)
        {
            _cache = Component.localPosition;
            _cache.z = value;
            Component.localPosition = _cache;
        }
        
        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }

#if !SHIZO_TWEEN_DISABLE_EXTENSIONS
    internal static partial class ShizoTweenExtensions
    {
        // LocalPosition
        public static LocalPositionTween TweenLocalPosition(this Component self, Vector3 to, float duration) => 
            new LocalPositionTween(self.gameObject, to, duration);
        
        public static LocalPositionTween TweenLocalPosition(this GameObject self, Vector3 to, float duration) => 
            new LocalPositionTween(self, to, duration);
        
        public static LocalPositionTween TweenLocalPosition(this Transform self, Vector3 to, float duration) => 
            new LocalPositionTween(self, to, duration);
        
        // LocalPosition X
        public static LocalPositionXTween TweenLocalPositionX(this Component self, float to, float duration) => 
            new LocalPositionXTween(self.gameObject, to, duration);
        
        public static LocalPositionXTween TweenLocalPositionX(this GameObject self, float to, float duration) => 
            new LocalPositionXTween(self, to, duration);
        
        public static LocalPositionXTween TweenLocalPositionX(this Transform self, float to, float duration) => 
            new LocalPositionXTween(self, to, duration);
        
        // LocalPosition Y
        public static LocalPositionYTween TweenLocalPositionY(this Component self, float to, float duration) => 
            new LocalPositionYTween(self.gameObject, to, duration);
        
        public static LocalPositionYTween TweenLocalPositionY(this GameObject self, float to, float duration) => 
            new LocalPositionYTween(self, to, duration);
        
        public static LocalPositionYTween TweenLocalPositionY(this Transform self, float to, float duration) => 
            new LocalPositionYTween(self, to, duration);
        
        // LocalPosition Z
        public static LocalPositionZTween TweenLocalPositionZ(this Component self, float to, float duration) => 
            new LocalPositionZTween(self.gameObject, to, duration);
        
        public static LocalPositionZTween TweenLocalPositionZ(this GameObject self, float to, float duration) => 
            new LocalPositionZTween(self, to, duration);
        
        public static LocalPositionZTween TweenLocalPositionZ(this Transform self, float to, float duration) => 
            new LocalPositionZTween(self, to, duration);
    }
#endif
}