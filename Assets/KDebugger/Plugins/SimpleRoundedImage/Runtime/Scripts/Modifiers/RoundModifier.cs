using UnityEngine;

namespace Kato.SimpleRoundedImage.Modifiers
{
    public sealed class RoundModifier : SRImageModifier
    {
        public override Vector4 Calculate(Rect imageRect)
        {
            return 0.5f * Mathf.Min(imageRect.width, imageRect.height) * Vector4.one;
        }
    }
}