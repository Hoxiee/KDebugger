using UnityEngine;

namespace Kato.SimpleRoundedImage.Modifiers
{
    public sealed class UniformModifier : SRImageModifier
    {
        [SerializeField] private float _radius;

        public float Radius
        {
            get => _radius;
            set
            {
                _radius = value;
                Graphic.SetVerticesDirty();
            }
        }
        
        public override Vector4 Calculate(Rect imageRect)
        {
            return _radius * Vector4.one;
        }
    }
}