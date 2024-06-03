using System;
using UnityEngine;

namespace ShizoGames.Tweening
{
    [Serializable]
    public class PositionTween : ShizoTween<Vector3, Transform>
    {
        internal PositionTween() { }
        public PositionTween(Transform target, Vector3 to, float duration) : base(target, to, duration) { }
        public PositionTween(GameObject target, Vector3 to, float duration) : base(target, to, duration) { }
        public PositionTween(Vector3 to, float duration) : base(to, duration) { }
        
        protected override Vector3 GetValue() => Component.position;
        protected override void ApplyValue(Vector3 value) => Component.position = value;
        protected override Vector3 Lerp(Vector3 from, Vector3 to, float easedT) => Vector3.Lerp(from, to, easedT);
    }
    
    [Serializable]
    public class PositionXTween : ShizoTween<float, Transform>
    {
        internal PositionXTween() { }
        public PositionXTween(Transform target, float to, float duration) : base(target, to, duration) { }
        public PositionXTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        public PositionXTween(float to, float duration) : base(to, duration) { }
        
        private Vector3 _cache;
        
        protected override float GetValue() => Component.position.x;
        
        protected override void ApplyValue(float value)
        {
            _cache = Component.position;
            _cache.x = value;
            Component.position = _cache;
        }
        
        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }
    
    [Serializable]
    public class PositionYTween : ShizoTween<float, Transform>
    {
        internal PositionYTween() { }
        public PositionYTween(Transform target, float to, float duration) : base(target, to, duration) { }
        public PositionYTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        public PositionYTween(float to, float duration) : base(to, duration) { }
        
        private Vector3 _cache;
        
        protected override float GetValue() => Component.position.y;
        
        protected override void ApplyValue(float value)
        {
            _cache = Component.position;
            _cache.y = value;
            Component.position = _cache;
        }
        
        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }
    
    [Serializable]
    public class PositionZTween : ShizoTween<float, Transform>
    {
        internal PositionZTween() { }
        public PositionZTween(Transform target, float to, float duration) : base(target, to, duration) { }
        public PositionZTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        public PositionZTween(float to, float duration) : base(to, duration) { }
        
        private Vector3 _cache;
        
        protected override float GetValue() => Component.position.z;
        
        protected override void ApplyValue(float value)
        {
            _cache = Component.position;
            _cache.z = value;
            Component.position = _cache;
        }
        
        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }
    
#if !SHIZO_TWEEN_DISABLE_EXTENSIONS
    internal static partial class ShizoTweenExtensions
    {
        // Position
        public static PositionTween TweenPosition(this Component self, Vector3 to, float duration) => 
            new PositionTween(self.gameObject, to, duration);
        
        public static PositionTween TweenPosition(this GameObject self, Vector3 to, float duration) => 
            new PositionTween(self, to, duration);
        
        public static PositionTween TweenPosition(this Transform self, Vector3 to, float duration) => 
            new PositionTween(self, to, duration);
        
        // Position X
        public static PositionXTween TweenPositionX(this Component self, float to, float duration) => 
            new PositionXTween(self.gameObject, to, duration);
        
        public static PositionXTween TweenPositionX(this GameObject self, float to, float duration) => 
            new PositionXTween(self, to, duration);
        
        public static PositionXTween TweenPositionX(this Transform self, float to, float duration) => 
            new PositionXTween(self, to, duration);
        
        // Position Y
        public static PositionYTween TweenPositionY(this Component self, float to, float duration) => 
            new PositionYTween(self.gameObject, to, duration);
        
        public static PositionYTween TweenPositionY(this GameObject self, float to, float duration) => 
            new PositionYTween(self, to, duration);
        
        public static PositionYTween TweenPositionY(this Transform self, float to, float duration) => 
            new PositionYTween(self, to, duration);
        
        // Position Z
        public static PositionZTween TweenPositionZ(this Component self, float to, float duration) => 
            new PositionZTween(self.gameObject, to, duration);
        
        public static PositionZTween TweenPositionZ(this GameObject self, float to, float duration) => 
            new PositionZTween(self, to, duration);
        
        public static PositionZTween TweenPositionZ(this Transform self, float to, float duration) => 
            new PositionZTween(self, to, duration);
    }
#endif
}