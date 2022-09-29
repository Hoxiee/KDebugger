using UnityEngine;

namespace Kato.SimpleRoundedImage.Modifiers
{
    public sealed class SideModifier : SRImageModifier
    {
        [SerializeField] private float _radius;
        [SerializeField] private ImageSide _side;
        
        public float Radius
        {
            get => _radius;
            set
            {
                _radius = value;
                Graphic.SetVerticesDirty();
            }
        }
        
        public ImageSide Side
        {
            get => _side;
            set => _side = value;
        }
        
        public override Vector4 Calculate(Rect imageRect)
        {
            switch (_side)
            {
                case ImageSide.Top:
                    return new Vector4(_radius, _radius, 0f, 0f);
                case ImageSide.Bottom:
                    return new Vector4(0f, 0f, _radius, _radius);
                case ImageSide.Left:
                    return new Vector4(_radius, 0f, 0f, _radius);
                case ImageSide.Right:
                    return new Vector4(0f, _radius, _radius, 0f);
                default:
                    return Vector4.zero;
            }
        }
        
        public enum ImageSide
        {
            Top,
            Bottom,
            Left,
            Right,
        }
    }
}