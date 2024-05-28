using System;
using System.Collections;
using UnityEngine;

namespace KDebugger.Core.Tweening
{
    public class ShizoTweenCoroutineRunner : MonoBehaviour, IDisposable
    {
        private ITweenRun _tweenRun;
        
        public bool TweenBelongsThisRunner(ShizoTween tween)
        {
            return ReferenceEquals((ShizoTween)_tweenRun, tween);
        }
        
        public void Run(ShizoTween tween)
        {
            if (_tweenRun != null) return;
            
            _tweenRun = tween;
            
            if (_tweenRun.IsRun) return;
            
            StartCoroutine(RunCoroutine((ShizoTween)_tweenRun));
            
            _tweenRun.Rewind();
            _tweenRun.IsRun = true;
        }
        
        public void Dispose()
        {
            if (_tweenRun == null || !_tweenRun.IsRun) return;
            
            StopAllCoroutines();
            
            if (!_tweenRun.IsCompleted)
            {
                _tweenRun.Cancel();
            }
            
            _tweenRun.IsRun = false;
            
            Destroy(this);
        }

        private void Awake()
        {
            Awaked();
        }

        private void OnDestroy()
        {
            if (_tweenRun != null && _tweenRun.IsRun)
            {
                if (!_tweenRun.IsCompleted)
                {
                    _tweenRun.Cancel();
                }

                _tweenRun.IsRun = false;
            }

            Destroyed();
        }
        
        private void OnEnable()
        {
            if (_tweenRun != null)
            {
                switch (((ShizoTween)_tweenRun).DisablingBehaviour)
                {
                    case ShizoTween.DisablingBehaviourType.ContinueAfterDisable:
                        _tweenRun.Continue();
                        break;
                }
            }
            
            Enabled();
        }
        
        private void OnDisable()
        {
            if (_tweenRun == null) return;

            switch (((ShizoTween)_tweenRun).DisablingBehaviour)
            {
                case ShizoTween.DisablingBehaviourType.ContinueAfterDisable:
                    _tweenRun.Pause();
                    break;
                case ShizoTween.DisablingBehaviourType.CompleteAfterDisable:
                    _tweenRun.Complete();
                    break;
            }

            Disabled();
        }
        
        internal static IEnumerator RunCoroutine(ShizoTween tween)
        {
            if (((ITweenRun)tween).IsCompleted)
            {
                yield break;
            }
            
            tween.Update();
            
            yield return new WaitForEndOfFrame();
        }
        
        protected virtual void Awaked(){}
        protected virtual void Destroyed(){}
        protected virtual void Enabled(){}
        protected virtual void Disabled(){}
    }
}