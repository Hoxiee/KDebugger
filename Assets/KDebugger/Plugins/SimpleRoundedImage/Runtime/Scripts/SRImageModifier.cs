using UnityEngine;
using UnityEngine.UI;

namespace Kato.SimpleRoundedImage
{
	[DisallowMultipleComponent]
    public abstract class SRImageModifier : MonoBehaviour
    {
        private Graphic _graphic;
        
        protected Graphic Graphic => _graphic = _graphic 
            ? _graphic 
            : GetComponent<Graphic>();
        
        public abstract Vector4 Calculate(Rect imageRect);
    }
}