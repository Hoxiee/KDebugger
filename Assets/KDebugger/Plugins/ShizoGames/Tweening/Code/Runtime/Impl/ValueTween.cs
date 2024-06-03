using System;
using UnityEngine;
using UnityEngine.Events;

namespace ShizoGames.Tweening
{
    [Serializable]
    public abstract class ValueTween<TValue> : ShizoTween<TValue>
    {
        [SerializeField] private UnityEvent<TValue> _onValueChanged;
        
        private readonly Func<TValue> _getter;
        private readonly Action<TValue> _setter;
        
        protected ValueTween()
        {
        }
        
        protected ValueTween(TValue from, TValue to, Action<TValue> setter, float duration) : base(to, duration)
        {
            From = from;
            _setter = setter;
        }
        
        protected ValueTween(Func<TValue> getter, Action<TValue> setter, TValue to, float duration) : base(to, duration)
        {
            _setter = setter;
            _getter = getter;
        }
        
        protected sealed override TValue GetValue()
        {
            return _getter == null ? From : _getter.Invoke();
        }
        
        protected sealed override void ApplyValue(TValue value)
        {
            _setter.Invoke(value);
            _onValueChanged?.Invoke(value);
        }
        
        protected sealed override TValue Lerp(TValue from, TValue to, float easedT)
        {
            return LerpValue(from, to, easedT);
        }
        
        protected abstract TValue LerpValue(TValue from, TValue to, float t);
    }
    
    public class ValueToTween<T> : ValueTween<T>
    {
        public ValueToTween(T from, T to, Action<T> setter, float duration) : base(from, to, setter, duration) { }
        public ValueToTween(Func<T> getter, Action<T> setter, T to, float duration) : base(getter, setter, to, duration) { }
        public ValueToTween(Func<T> getter, Action<T> setter, Func<T, float, T> lerp, T to, float duration) : base(getter, setter, to, duration)
        {
            _lerp = lerp;
        }
        
        private readonly Func<T, float, T> _lerp;
        
        protected override T LerpValue(T from, T to, float t)
        {
            if (_lerp != null)
            {
                return _lerp.Invoke(to, t);
            }
            
            if (typeof(T) == typeof(float))
            {
                return (T)(object)Mathf.Lerp((float)(object)from, (float)(object)to, t);
            }
            if (typeof(T) == typeof(int))
            {
                return (T)(object)Mathf.RoundToInt(Mathf.Lerp((int)(object)from, (int)(object)to, t));
            }
            if (typeof(T) == typeof(Vector2))
            {
                return (T)(object)Vector2.Lerp((Vector2)(object)from, (Vector2)(object)to, t);
            }
            if (typeof(T) == typeof(Vector3))
            {
                return (T)(object)Vector3.Lerp((Vector3)(object)from, (Vector3)(object)to, t);
            }
            if (typeof(T) == typeof(Vector4))
            {
                return (T)(object)Vector4.Lerp((Vector4)(object)from, (Vector4)(object)to, t);
            }
            if (typeof(T) == typeof(Color))
            {
                return (T)(object)Color.Lerp((Color)(object)from, (Color)(object)to, t);
            }
            if (typeof(T) == typeof(Quaternion))
            {
                return (T)(object)Quaternion.Lerp((Quaternion)(object)from, (Quaternion)(object)to, t);
            }
            
            return default;
        }
    }
    
    [Serializable]
    public class ValueFloatTween : ValueTween<float>
    {
        internal ValueFloatTween() { }
        public ValueFloatTween(float from, float to, Action<float> setter, float duration) : base(from, to, setter, duration) { }
        public ValueFloatTween(Func<float> getter, Action<float> setter, float to, float duration) : base(getter, setter, to, duration) { }
        
        protected override float LerpValue(float from, float to, float t) => Mathf.Lerp(from, to, t);
    }
    
    [Serializable]
    public class ValueIntTween : ValueTween<int>
    {
        internal ValueIntTween() { }
        public ValueIntTween(int from, int to, Action<int> setter, float duration) : base(from, to, setter, duration) { }
        public ValueIntTween(Func<int> getter, Action<int> setter, int to, float duration) : base(getter, setter, to, duration) { }
        
        protected override int LerpValue(int from, int to, float t) => Mathf.RoundToInt(Mathf.Lerp(from, to, t));
    }
    
    [Serializable]
    public class ValueVector2Tween : ValueTween<Vector2>
    {
        internal ValueVector2Tween() { }
        public ValueVector2Tween(Vector2 from, Vector2 to, Action<Vector2> setter, float duration) : base(from, to, setter, duration) { }
        public ValueVector2Tween(Func<Vector2> getter, Action<Vector2> setter, Vector2 to, float duration) : base(getter, setter, to, duration) { }
        
        protected override Vector2 LerpValue(Vector2 from, Vector2 to, float t) => Vector2.Lerp(from, to, t);
    }
    
    [Serializable]
    public class ValueVector3Tween : ValueTween<Vector3>
    {
        internal ValueVector3Tween() { }
        public ValueVector3Tween(Vector3 from, Vector3 to, Action<Vector3> setter, float duration) : base(from, to, setter, duration) { }
        public ValueVector3Tween(Func<Vector3> getter, Action<Vector3> setter, Vector3 to, float duration) : base(getter, setter, to, duration) { }
        
        protected override Vector3 LerpValue(Vector3 from, Vector3 to, float t) => Vector3.Lerp(from, to, t);
    }
    
    [Serializable]
    public class ValueVector4Tween : ValueTween<Vector4>
    {
        internal ValueVector4Tween() { }
        public ValueVector4Tween(Vector4 from, Vector4 to, Action<Vector4> setter, float duration) : base(from, to, setter, duration) { }
        public ValueVector4Tween(Func<Vector4> getter, Action<Vector4> setter, Vector4 to, float duration) : base(getter, setter, to, duration) { }
        
        protected override Vector4 LerpValue(Vector4 from, Vector4 to, float t) => Vector4.Lerp(from, to, t);
    }
    
    [Serializable]
    public class ValueColorTween : ValueTween<Color>
    {
        internal ValueColorTween() { }
        public ValueColorTween(Color from, Color to, Action<Color> setter, float duration) : base(from, to, setter, duration) { }
        public ValueColorTween(Func<Color> getter, Action<Color> setter, Color to, float duration) : base(getter, setter, to, duration) { }
        
        protected override Color LerpValue(Color from, Color to, float t) => Color.Lerp(from, to, t);
    }
    
    [Serializable]
    public class ValueQuaternionTween : ValueTween<Quaternion>
    {
        internal ValueQuaternionTween() { }
        public ValueQuaternionTween(Quaternion from, Quaternion to, Action<Quaternion> setter, float duration) : base(from, to, setter, duration) { }
        public ValueQuaternionTween(Func<Quaternion> getter, Action<Quaternion> setter, Quaternion to, float duration) : base(getter, setter, to, duration) { }
        
        protected override Quaternion LerpValue(Quaternion from, Quaternion to, float t) => Quaternion.Lerp(from, to, t);
    }
    
#if !SHIZO_TWEEN_DISABLE_EXTENSIONS
    internal static partial class ShizoTweenExtensions
    {
        public static ValueTween<T> TweenTo<T>(this Component self, Func<T> getter, Action<T> setter, T to, float duration) => 
            new ValueToTween<T>(getter, setter, to, duration);
        
        public static ValueTween<T> TweenTo<T>(this GameObject self, Func<T> getter, Action<T> setter, T to, float duration) => 
            new ValueToTween<T>(getter, setter, to, duration);
        
        public static ValueTween<TTo> TweenTo<TTo>(this Component self, Func<TTo> getter, Action<TTo> setter, Func<TTo, float, TTo> lerp, 
            TTo to, float duration) => new ValueToTween<TTo>(getter, setter, lerp, to, duration);
        
        public static ValueTween<T> TweenTo<T>(this GameObject self, Func<T> getter, Action<T> setter, Func<T, float, T> lerp, 
            T to, float duration) => new ValueToTween<T>(getter, setter, lerp, to, duration);
    }
#endif
}