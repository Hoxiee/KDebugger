using System;
using UnityEngine;
using UnityEngine.UI;

namespace ShizoGames.Tweening
{
    [Serializable]
    public class GraphicAlphaTween : ShizoTween<float, Graphic>
    {
        internal GraphicAlphaTween() { }
        public GraphicAlphaTween(Graphic target, float to, float duration) : base(target, to, duration) { }
        public GraphicAlphaTween(GameObject target, float to, float duration) : base(target, to, duration) { }
        public GraphicAlphaTween(float to, float duration) : base(to, duration) { }
        
        private Color _cache;
        
        protected override float GetValue() => Component.color.a;
        
        protected override void ApplyValue(float value)
        {
            _cache = Component.color;
            _cache.a = value;
            Component.color = _cache;
        }
        
        protected override float Lerp(float from, float to, float easedT) => Mathf.Lerp(from, to, easedT);
    }
    
    [Serializable]
    public class GraphicColorTween : ShizoTween<Color, Graphic>
    {
        internal GraphicColorTween() { }
        public GraphicColorTween(Graphic target, Color to, float duration) : base(target, to, duration) { }
        public GraphicColorTween(GameObject target, Color to, float duration) : base(target, to, duration) { }
        public GraphicColorTween(Color to, float duration) : base(to, duration) { }
        
        [SerializeField] private bool _useAlpha = true;

        private Color _cache;
        
        public ShizoTween<Color, Graphic> SetUseAlpha(bool use)
        {
            _useAlpha = use;
            return this;
        }
        
        protected override Color GetValue() => Component.color;
        
        protected override void ApplyValue(Color value)
        {
            _cache = value;
            if (!_useAlpha) _cache.a = Component.color.a;
            Component.color = _cache;
        }
        
        protected override Color Lerp(Color from, Color to, float easedT) => Color.Lerp(from, to, easedT);
    }
    
#if !SHIZO_TWEEN_DISABLE_EXTENSIONS
    internal static partial class ShizoTweenExtensions
    {
        // Graphic Alpha
        public static GraphicAlphaTween TweenGraphicAlpha(this Component self, float to, float duration) => 
            new GraphicAlphaTween(self.gameObject, to, duration);
        
        public static GraphicAlphaTween TweenGraphicAlpha(this GameObject self, float to, float duration) => 
            new GraphicAlphaTween(self, to, duration);
        
        public static GraphicAlphaTween TweenGraphicAlpha(this Graphic self, float to, float duration) => 
            new GraphicAlphaTween(self, to, duration);
        
        // Graphic Color
        public static GraphicColorTween TweenGraphicColor(this Component self, Color to, float duration) => 
            new GraphicColorTween(self.gameObject, to, duration);
        
        public static GraphicColorTween TweenGraphicColor(this GameObject self, Color to, float duration) => 
            new GraphicColorTween(self, to, duration);
        
        public static GraphicColorTween TweenGraphicColor(this Graphic self, Color to, float duration) => 
            new GraphicColorTween(self, to, duration);
        
        public static ShizoTween<Color, Graphic> SetUseAlpha(this ShizoTween<Color, Graphic> tween, bool use)
        {
            if (tween is GraphicColorTween a) return a.SetUseAlpha(use);
            
            return tween;
        }
    }
#endif
}