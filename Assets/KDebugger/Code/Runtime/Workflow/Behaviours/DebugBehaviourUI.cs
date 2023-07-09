using UnityEngine;

namespace KDebugger.Workflow
{
    public abstract class DebugBehaviourUI : DebugBehaviour
    {
        private RectTransform _rectTransform;
        
        public RectTransform RectTransform => _rectTransform ??= transform as RectTransform;
    }
}