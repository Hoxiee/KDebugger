using UnityEngine;

namespace KDebugger
{
    public class KMonoBehaviour : MonoBehaviour
    {
        private RectTransform _rectTransform;
        protected RectTransform RectTransform => _rectTransform
            ? _rectTransform
            : _rectTransform = (RectTransform)transform;
    }
}