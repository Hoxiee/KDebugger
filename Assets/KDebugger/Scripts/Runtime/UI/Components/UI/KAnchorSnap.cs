using UnityEngine;

namespace KDebugger.UI.Components.UI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("KDebugger/UI/K Anchor Snap")]
    public sealed class KAnchorSnap : MonoBehaviour
    {
        [SerializeField] private int _segmentCount = 3;
        [SerializeField] private RectTransform _container;

        private Segment[] _segments;

        private RectTransform _rectTransform;
        private RectTransform RectTransform => _rectTransform
            ? _rectTransform
            : _rectTransform = transform as RectTransform;

        private void Start()
        {
            _container = _container ? _container : transform.parent as RectTransform;
            
            Calculate();
        }

        private void OnRectTransformDimensionsChange()
        {
            Calculate();
        }

        public void Calculate()
        {
            _container.pivot = Vector2.zero;

            var totalSegments = _segmentCount * _segmentCount;
            var segmentWidth = _container.rect.width / _segmentCount;
            var segmentHeight = _container.rect.height / _segmentCount;
            
            _segments = new Segment[totalSegments];
            for (var i = 0; i < _segments.Length; i++)
            {
                var column = i % _segmentCount;
                var row = i / _segmentCount;

                var rect = new Rect(segmentWidth * column, segmentHeight * row, segmentWidth, segmentHeight);
                var anchor = Vector2.zero;

                if (column == 0)
                    anchor.x = 0f;
                else if (column == _segmentCount - 1)
                    anchor.x = 1f;
                else
                    anchor.x = 0.5f;

                if (row == 0)
                    anchor.y = 0f;
                else if (row == _segmentCount - 1)
                    anchor.y = 1f;
                else
                    anchor.y = 0.5f;

                _segments[i] = new Segment(rect, anchor);
            }
        }

        public void Snap()
        {
            var localPosition = RectTransform.localPosition;
            
            foreach (var segment in _segments)
            {
                var rect = segment.Rect;
                
                if (!rect.Contains(localPosition)) continue;
                
                RectTransform.anchorMin = segment.Anchor;
                RectTransform.anchorMax = segment.Anchor;
                RectTransform.localPosition = localPosition;
                    
                break;
            }
        }
        
        public readonly struct Segment
        {
            public readonly Rect Rect;
            public readonly Vector2 Anchor;

            public Segment(Rect rect, Vector2 anchor)
            {
                Rect = rect;
                Anchor = anchor;
            }
        }
    }
}