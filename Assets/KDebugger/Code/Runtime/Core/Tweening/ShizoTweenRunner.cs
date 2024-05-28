using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Core.Tweening
{
    public class ShizoTweenRunner : MonoBehaviour
    {
        private static ShizoTweenRunner _instance;
        private static ShizoTweenRunner Instance
        {
            get
            {
                if (_instance != null) return _instance;
                
                var instance = FindAnyObjectByType<ShizoTweenRunner>();
                if (instance) return _instance = instance;
                
                _instance = new GameObject("KTween Runner").AddComponent<ShizoTweenRunner>();
                // _instance.hideFlags |= HideFlags.HideInHierarchy;
                
                return _instance;
            }
        }
        
        private readonly List<ShizoTween> _tweens = new List<ShizoTween>();
        
        public static bool Run(ShizoTween tween)
        {
            ITweenRun tweenRun = tween;
            
            if (!tween.IsValid()) return false;
            if (tweenRun.IsRun) return false;
            
            Instance._tweens.Add(tween);
            
            tweenRun.Rewind();
            tweenRun.IsRun = true;
            
            return true;
        }
        
        public static bool Stop(ShizoTween tween)
        {
            ITweenRun tweenRun = tween;
            
            if (!tweenRun.IsRun) return false;
            
            Instance._tweens.Remove(tween);
            
            tweenRun.IsRun = false;
            
            return true;
        }
        
        private void Update()
        {
            foreach (var tween in _tweens.ToArray())
            {
                ITweenRun tweenRun = tween;
                
                if (tweenRun.IsCompleted)
                {
                    Stop(tween);
                    
                    continue;
                }
                
                tween.Update();
            }
        }
    }
    
    public class Example : MonoBehaviour
    {
        private void Start()
        {
            var test = GetComponent<Graphic>()
                .TweenGraphicColor(Color.black, 1f)
                .RunAsCoroutine();
            
            // var tander = GetComponent<Graphic>()
            //     .TweenTo(
            //         getter: () => 1,
            //         setter: i => { },
            //         lerp: (i, f) => 
            //     .RunAsRunner();

            // var tween = new ValueFloatTween(0f, 1f, 2f, v => { Debug.Log(v); })
            //     .SetInfinite(true)
            //     .SetUnscaledTime()
            //     .RunAsCoroutine(this);
            //
            // var tween2 = new CanvasGroupAlphaTween(1f, 2f)
            //     .SetComponentFromTarget(this)
            //     .SetEase(Easing.EaseInBack);
            //
            // new ValueFloatTween(0f, 1f, 2f, value => Debug.Log(value))
            //     .SetEase(t => t * t)
            //     .SetOnComplete(() => Debug.Log("Tween complete"))
            //     .RunAsRunner();

            // GetComponent<Image>().TweenAnchorMax()
        }
    }
}