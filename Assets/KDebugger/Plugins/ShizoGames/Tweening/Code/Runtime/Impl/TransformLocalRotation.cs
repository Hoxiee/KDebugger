using System;
using UnityEngine;

namespace ShizoGames.Tweening
{
    [Serializable]
    public class LocalRotationTween : ShizoTween<Vector3, Transform>
    {
        internal LocalRotationTween() { }
        public LocalRotationTween(Transform target, Vector3 to, float duration) : base(target, to, duration) { }
        public LocalRotationTween(GameObject target, Vector3 to, float duration) : base(target, to, duration) { }
        public LocalRotationTween(Vector3 to, float duration) : base(to, duration) { }
        
        protected override Vector3 GetValue() => Component.localEulerAngles;
        protected override void ApplyValue(Vector3 value) => Component.localEulerAngles = value;
        protected override Vector3 Lerp(Vector3 from, Vector3 to, float easedT) => Vector3.Lerp(from, to, easedT);
    }
    
    [Serializable]
    public class LocalRotationXTween : ShizoTween<float, Transform>
    {
        internal LocalRotationXTween() { }
        public LocalRotationXTween(Transform target, float to, float duration) : base(target, to, duration) { }
        public LocalRotationXTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        public LocalRotationXTween(float to, float duration) : base(to, duration) { }
        
        private Vector3 _cache;
        
        protected override float GetValue() => Component.localEulerAngles.x;
        
        protected override void ApplyValue(float value)
        {
            _cache = Component.localEulerAngles;
            _cache.x = value;
            Component.localEulerAngles = _cache;
        }
        
        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }
    
    [Serializable]
    public class LocalRotationYTween : ShizoTween<float, Transform>
    {
        internal LocalRotationYTween() { }
        public LocalRotationYTween(Transform target, float to, float duration) : base(target, to, duration) { }
        public LocalRotationYTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        public LocalRotationYTween(float to, float duration) : base(to, duration) { }
        
        private Vector3 _cache;
        
        protected override float GetValue() => Component.localEulerAngles.y;
        
        protected override void ApplyValue(float value)
        {
            _cache = Component.localEulerAngles;
            _cache.y = value;
            Component.localEulerAngles = _cache;
        }
        
        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }
    
    [Serializable]
    public class LocalRotationZTween : ShizoTween<float, Transform>
    {
        internal LocalRotationZTween() { }
        public LocalRotationZTween(Transform target, float to, float duration) : base(target, to, duration) { }
        public LocalRotationZTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        public LocalRotationZTween(float to, float duration) : base(to, duration) { }
        
        private Vector3 _cache;
        
        protected override float GetValue() => Component.localEulerAngles.z;
        
        protected override void ApplyValue(float value)
        {
            _cache = Component.localEulerAngles;
            _cache.z = value;
            Component.localEulerAngles = _cache;
        }
        
        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }
    
#if !SHIZO_TWEEN_DISABLE_EXTENSIONS
    internal static partial class ShizoTweenExtensions
    {
        // LocalRotation
        public static LocalRotationTween TweenLocalRotation(this Component self, Vector3 to, float duration) => 
            new LocalRotationTween(self.gameObject, to, duration);
        
        public static LocalRotationTween TweenLocalRotation(this GameObject self, Vector3 to, float duration) => 
            new LocalRotationTween(self, to, duration);
        
        public static LocalRotationTween TweenLocalRotation(this Transform self, Vector3 to, float duration) => 
            new LocalRotationTween(self, to, duration);
        
        // LocalRotation X
        public static LocalRotationXTween TweenLocalRotationX(this Component self, float to, float duration) => 
            new LocalRotationXTween(self.gameObject, to, duration);
        
        public static LocalRotationXTween TweenLocalRotationX(this GameObject self, float to, float duration) => 
            new LocalRotationXTween(self, to, duration);
        
        public static LocalRotationXTween TweenLocalRotationX(this Transform self, float to, float duration) => 
            new LocalRotationXTween(self, to, duration);
        
        // LocalRotation Y
        public static LocalRotationYTween TweenLocalRotationY(this Component self, float to, float duration) => 
            new LocalRotationYTween(self.gameObject, to, duration);
        
        public static LocalRotationYTween TweenLocalRotationY(this GameObject self, float to, float duration) => 
            new LocalRotationYTween(self, to, duration);
        
        public static LocalRotationYTween TweenLocalRotationY(this Transform self, float to, float duration) => 
            new LocalRotationYTween(self, to, duration);
        
        // LocalRotation Z
        public static LocalRotationZTween TweenLocalRotationZ(this Component self, float to, float duration) => 
            new LocalRotationZTween(self.gameObject, to, duration);
        
        public static LocalRotationZTween TweenLocalRotationZ(this GameObject self, float to, float duration) => 
            new LocalRotationZTween(self, to, duration);
        
        public static LocalRotationZTween TweenLocalRotationZ(this Transform self, float to, float duration) => 
            new LocalRotationZTween(self, to, duration);
    }
#endif
}