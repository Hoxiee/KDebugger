using UnityEngine;

namespace Kato.SimpleRoundedImage.Modifiers
{
    public sealed class DiagonalModifier : SRImageModifier
    {
        [SerializeField] private float _radius;
        [SerializeField] private DiagonalDirection _direction;
        
        public float Radius
        {
            get => _radius;
            set
            {
                _radius = value;
                Graphic.SetVerticesDirty();
            }
        }
        
        public DiagonalDirection Direction
        {
            get => _direction;
            set => _direction = value;
        }
        
        public override Vector4 Calculate(Rect imageRect)
        {
            switch (_direction)
            {
                case DiagonalDirection.TopLeftAndBottomRight:
                    return new Vector4(_radius, 0f, _radius, 0f);
                case DiagonalDirection.TopRightAndBottomLeft:
                    return new Vector4(0f, _radius, 0f, _radius);
                default:
                    return Vector4.zero;
            }
        }
        
        public enum DiagonalDirection
        {
            TopLeftAndBottomRight,
            TopRightAndBottomLeft,
        }
    }
}