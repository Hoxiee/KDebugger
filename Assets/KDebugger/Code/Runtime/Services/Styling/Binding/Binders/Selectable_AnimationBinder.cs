using System;
using KDebugger.Plugins.TriInspector;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Styling.Binding
{
    [DeclareFoldoutGroup("Animation Triggers")]
    [Serializable]
    public sealed class Selectable_AnimationBinder : BinderBaseWith<Selectable>
    {
        [SerializeField] private RuntimeAnimatorController _controller;

        [Group("Animation Triggers")]
        [SerializeField] private AnimationTriggers _animationTriggers = new AnimationTriggers();

        protected override void OnInit()
        {
        }
        
        protected override void OnDispose()
        {
        }
        
        protected override void OnBind(Selectable component)
        {
            if (!component) return;
            
            component.transition = Selectable.Transition.Animation;

            component.animationTriggers = _animationTriggers;
            if (component.TryGetComponent<Animator>(out var animator))
            {
                animator.runtimeAnimatorController = _controller;
            }
        }

        protected override void OnUnbind(Selectable component)
        {
        }
    }
}