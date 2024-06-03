using System;
using UnityEngine;

namespace ShizoGames.Tweening
{
    [Serializable]
    public class RotationTween : ShizoTween<Vector3, Transform>
    {
        internal RotationTween() { }
        public RotationTween(Transform target, Vector3 to, float duration) : base(target, to, duration) { }
        public RotationTween(GameObject target, Vector3 to, float duration) : base(target, to, duration) { }
        public RotationTween(Vector3 to, float duration) : base(to, duration) { }
        
        protected override Vector3 GetValue() => Component.eulerAngles;
        protected override void ApplyValue(Vector3 value) => Component.eulerAngles = value;
        protected override Vector3 Lerp(Vector3 from, Vector3 to, float easedT) => Vector3.Lerp(from, to, easedT);
    }
    
    [Serializable]
    public class RotationXTween : ShizoTween<float, Transform>
    {
        internal RotationXTween() { }
        public RotationXTween(Transform target, float to, float duration) : base(target, to, duration) { }
        public RotationXTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        public RotationXTween(float to, float duration) : base(to, duration) { }
        
        private Vector3 _cache;
        
        protected override float GetValue() => Component.eulerAngles.x;
        
        protected override void ApplyValue(float value)
        {
            _cache = Component.eulerAngles;
            _cache.x = value;
            Component.eulerAngles = _cache;
        }
        
        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }
    
    [Serializable]
    public class RotationYTween : ShizoTween<float, Transform>
    {
        internal RotationYTween() { }
        public RotationYTween(Transform target, float to, float duration) : base(target, to, duration) { }
        public RotationYTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        public RotationYTween(float to, float duration) : base(to, duration) { }
        
        private Vector3 _cache;
        
        protected override float GetValue() => Component.eulerAngles.y;
        
        protected override void ApplyValue(float value)
        {
            _cache = Component.eulerAngles;
            _cache.y = value;
            Component.eulerAngles = _cache;
        }
        
        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }
    
    [Serializable]
    public class RotationZTween : ShizoTween<float, Transform>
    {
        internal RotationZTween() { }
        public RotationZTween(Transform target, float to, float duration) : base(target, to, duration) { }
        public RotationZTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        public RotationZTween(float to, float duration) : base(to, duration) { }
        
        private Vector3 _cache;
        
        protected override float GetValue() => Component.eulerAngles.z;
        
        protected override void ApplyValue(float value)
        {
            _cache = Component.eulerAngles;
            _cache.z = value;
            Component.eulerAngles = _cache;
        }
        
        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }
    
#if !SHIZO_TWEEN_DISABLE_EXTENSIONS
    internal static partial class ShizoTweenExtensions
    {
        // Rotation
        public static RotationTween TweenRotation(this Component self, Vector3 to, float duration) => 
            new RotationTween(self.gameObject, to, duration);
        
        public static RotationTween TweenRotation(this GameObject self, Vector3 to, float duration) => 
            new RotationTween(self, to, duration);
        
        public static RotationTween TweenRotation(this Transform self, Vector3 to, float duration) => 
            new RotationTween(self, to, duration);
        
        // Rotation X
        public static RotationXTween TweenRotationX(this Component self, float to, float duration) => 
            new RotationXTween(self.gameObject, to, duration);
        
        public static RotationXTween TweenRotationX(this GameObject self, float to, float duration) => 
            new RotationXTween(self, to, duration);
        
        public static RotationXTween TweenRotationX(this Transform self, float to, float duration) => 
            new RotationXTween(self, to, duration);
        
        // Rotation Y
        public static RotationYTween TweenRotationY(this Component self, float to, float duration) => 
            new RotationYTween(self.gameObject, to, duration);
        
        public static RotationYTween TweenRotationY(this GameObject self, float to, float duration) => 
            new RotationYTween(self, to, duration);
        
        public static RotationYTween TweenRotationY(this Transform self, float to, float duration) => 
            new RotationYTween(self, to, duration);
        
        // Rotation Z
        public static RotationZTween TweenRotationZ(this Component self, float to, float duration) => 
            new RotationZTween(self.gameObject, to, duration);
        
        public static RotationZTween TweenRotationZ(this GameObject self, float to, float duration) => 
            new RotationZTween(self, to, duration);
        
        public static RotationZTween TweenRotationZ(this Transform self, float to, float duration) => 
            new RotationZTween(self, to, duration);
    }
#endif
}