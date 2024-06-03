using System;
using System.ComponentModel;
using KDebugger.Core;
using UnityEngine;

namespace ShizoGames.Tweening.UI
{
    public class ShizoTweenAnimationUI : ShizoTweenCoroutineRunner
    {
        [SerializeReference, Ref] private SequenceItem[] _sequence;
        
        protected override void Awaked()
        {
            foreach (var item in _sequence)
            {
                switch (item)
                {
                    case TweenSequenceItem tween:
                    {
                        tween.TweenConfigurator.ApplyConfiguratorData(tween.Config);
                        tween.Tween.DisablingBehaviour = ITween.DisablingBehaviourType.CompleteAfterDisable;
                        break;
                    }
                }
            }
        }
        
        private void Update()
        {
            
        }
        
        public abstract class SequenceItem
        {
            
        }
        
        [Serializable]
        [DisplayName("Animation")]
        public class AnimationSequenceItem : SequenceItem
        {
            [SerializeField] private AnimationTarget _target;
            [SerializeField] private AnimationTargetTask _task;
            
            public enum AnimationTarget
            {
                Transform,
                RectTransform,
                CanvasGroup,
                TextMeshPro,
                Image,
                Camera,
                UnityEvent,
            }
            
            [Flags]
            public enum AnimationTargetTask
            {
                
            }
        }
        
        [Serializable]
        [DisplayName("Tween")]
        public class TweenSequenceItem : SequenceItem
        {
            [SerializeReference] private ITweenConfigurator.Data _config;
            [SerializeReference, Ref] private ITween _tween;
            
            internal ITweenConfigurator.Data Config => _config;
            internal ITween Tween => _tween;
            
            internal ITweenConfigurator TweenConfigurator => (ITweenConfigurator)_tween;
        }
        
        [Serializable]
        [DisplayName("Wait")]
        public class WaitSequenceItem : SequenceItem
        {
            [SerializeField, Min(0)] private float _duration;

            public float Duration => _duration;
        }
        
        [Serializable]
        [DisplayName("Set Active")]
        public class SetActiveSequenceItem : SequenceItem
        {
            [SerializeField] private GameObject _object;
            [SerializeField] private bool _isActive;
            
            public GameObject Object => _object;
            public bool IsActive => _isActive;
        }
        
        [Serializable]
        [DisplayName("Block Input")]
        public class BlockInputSequenceItem : SequenceItem
        {
            [SerializeField] private bool _block;

            public bool Block => _block;
        }
        
        [Serializable]
        [DisplayName("Sfx")]
        public class SfxSequenceItem : SequenceItem
        {
            
        }
    }
}