using UnityEngine;

namespace NiDebugger
{
    public abstract class NiBehaviourUI : NiBehaviour
    {
        private RectTransform _rectTransform;
        
        // ReSharper disable once InconsistentNaming
        public RectTransform rectTransform => _rectTransform ??= (RectTransform)transform;
    }
}