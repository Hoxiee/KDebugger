using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Styling.Binding.Overrides
{
    [RequireComponent(typeof(Graphic))]
    public sealed class ThemeBinder_OverrideGraphicAlpha : ThemeBinder
    {
        [SerializeField, Range(0, 1)] private float _alpha;
        
        private Graphic _graphic;
        
        private Graphic Graphic => _graphic ??= GetComponent<Graphic>();
        
        protected override void OnBind()
        {
            var graphic = Graphic;
            
            graphic.color = new Color(graphic.color.r, graphic.color.g, graphic.color.b, _alpha);
        }
    }
}