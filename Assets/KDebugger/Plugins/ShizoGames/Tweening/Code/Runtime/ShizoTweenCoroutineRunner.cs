using System;
using System.Collections;
using UnityEngine;

namespace ShizoGames.Tweening
{
    public class ShizoTweenCoroutineRunner : MonoBehaviour, IDisposable
    {
        private ITween _tween;
        
        public bool TweenBelongsThisRunner(ITween tween)
        {
            return ReferenceEquals(_tween, tween);
        }
        
        public void Run(ITween tween)
        {
            if (_tween != null) return;
            
            _tween = tween;
            
            if (_tween.IsRun) return;
            
            StartCoroutine(RunCoroutine(tween));
            
            _tween.Rewind();
            _tween.IsRun = true;
        }
        
        public void Dispose()
        {
            if (_tween == null || !_tween.IsRun) return;
            
            StopAllCoroutines();
            
            if (!_tween.IsCompleted)
            {
                _tween.Cancel();
            }
            
            _tween.IsRun = false;
            
            Destroy(this);
        }

        private void Awake()
        {
            Awaked();
        }

        private void OnDestroy()
        {
            if (_tween != null && _tween.IsRun)
            {
                if (!_tween.IsCompleted)
                {
                    _tween.Cancel();
                }

                _tween.IsRun = false;
            }

            Destroyed();
        }
        
        private void OnEnable()
        {
            if (_tween != null)
            {
                switch (_tween.DisablingBehaviour)
                {
                    case ITween.DisablingBehaviourType.ContinueAfterDisable:
                        _tween.Continue();
                        break;
                }
            }
            
            Enabled();
        }
        
        private void OnDisable()
        {
            if (_tween == null) return;

            switch (_tween.DisablingBehaviour)
            {
                case ITween.DisablingBehaviourType.ContinueAfterDisable:
                    _tween.Pause();
                    break;
                case ITween.DisablingBehaviourType.CompleteAfterDisable:
                    _tween.Complete();
                    break;
            }

            Disabled();
        }
        
        internal static IEnumerator RunCoroutine(ITween tween)
        {
            if (tween.IsCompleted)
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