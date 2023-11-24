using System;
using System.Collections;
using UnityEngine;

namespace KDebugger.Tweener
{
    /// <summary>
    /// Tween class for performing value tweening on MonoBehaviour properties.
    /// </summary>
    public class Tween<T>
    {
        private readonly MonoBehaviour _target;
        private readonly float _duration;
        private bool _useUnscaledTime;
        private Action _onComplete;
        private Action _onCancel;

        private readonly Func<T> _getter;
        private readonly Action<T> _setter;
        private readonly Func<T, T, float, T> _step;
        private readonly T _to;

        private Coroutine _routine;

        /// <summary>
        /// Constructor for Tween with parameters.
        /// </summary>
        internal Tween(MonoBehaviour target, float duration, Func<T> getter, Action<T> setter,
            Func<T, T, float, T> step, T to)
        {
            _target = target;
            _duration = duration;
            _useUnscaledTime = false;
            _getter = getter;
            _setter = setter;
            _step = step;
            _to = to;
        }

        /// <summary>
        /// Sets whether to use unscaled time for the tween.
        /// </summary>
        /// <param name="useUnscaledTime">True to use unscaled time, false to use scaled time.</param>
        /// <returns>The Tween object for method chaining.</returns>
        public Tween<T> SetUseUnscaledTime(bool useUnscaledTime)
        {
            _useUnscaledTime = useUnscaledTime;

            return this;
        }

        /// <summary>
        /// Sets the callback for when the tween is complete.
        /// </summary>
        /// <param name="onComplete">The callback to be invoked when the tween is complete.</param>
        /// <returns>The Tween object for method chaining.</returns>
        public Tween<T> SetOnComplete(Action onComplete)
        {
            _onComplete = onComplete;

            return this;
        }

        /// <summary>
        /// Sets the callback for when the tween is canceled.
        /// </summary>
        /// <param name="onCancel">The callback to be invoked when the tween is canceled.</param>
        /// <returns>The Tween object for method chaining.</returns>
        public Tween<T> SetOnCancel(Action onCancel)
        {
            _onCancel = onCancel;

            return this;
        }

        /// <summary>
        /// Starts the tween.
        /// </summary>
        public Tween<T> Start()
        {
            _routine = _target.StartCoroutine(DoTween());

            return this;
        }
        
        /// <summary>
        /// Cancel the tween.
        /// </summary>
        public Tween<T> Cancel()
        {
            _target.StopCoroutine(_routine);
            
            return this;
        }

        /// <summary>
        /// Starts the tween with the specified coroutine.
        /// </summary>
        private IEnumerator DoTween()
        {
            var startValue = _getter.Invoke();
            var elapsed = 0f;

            while (elapsed < _duration)
            {
                var t = elapsed / _duration;
                var currentValue = _step.Invoke(startValue, _to, t);

                _setter.Invoke(currentValue);

                if (_useUnscaledTime)
                {
                    elapsed += Time.unscaledDeltaTime;
                }
                else
                {
                    elapsed += Time.deltaTime;
                }

                yield return null;
            }

            _onComplete?.Invoke();
        }
    }

    /// <summary>
    /// Extension methods for performing value tweening on MonoBehaviour properties.
    /// </summary>
    public static class TweenExtensions
    {
        /// <summary>
        /// Tween extension method for simple value types.
        /// </summary>
        public static Tween<T> Tween<T>(this MonoBehaviour monoBehaviour, Func<T> getter, Action<T> setter,
            T to, float duration) where T : struct
        {
            var tween = new Tween<T>(monoBehaviour, duration, getter, setter, Lerp, to);
            
            return tween;
        }

        /// <summary>
        /// Tween extension method for types that support addition and multiplication.
        /// </summary>
        public static Tween<T> Tween<T>(this MonoBehaviour monoBehaviour, Func<T> getter, Action<T> setter,
            Func<T, T, float, T> step, T to, float duration) where T : struct
        {
            var tween = new Tween<T>(monoBehaviour, duration, getter, setter, step, to);

            return tween;
        }

        // Example Lerp method for types that support addition and multiplication
        private static T Lerp<T>(T start, T end, float t) where T : struct
        {
            dynamic s = start;
            dynamic e = end;
            return s + (e - s) * t;
        }
    }
}