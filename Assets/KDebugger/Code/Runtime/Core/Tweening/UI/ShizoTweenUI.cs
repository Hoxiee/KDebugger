using UnityEngine;

namespace KDebugger.Core.Tweening.UI
{
    public class ShizoTweenUI : ShizoTweenCoroutineRunner
    {
        [SerializeReference, Ref] private ShizoTween[] _tweenSequence;
        
        protected override void Awaked()
        {
            
        }
    }
}