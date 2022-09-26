using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger.Runtime.UI.Components
{
    [ExecuteInEditMode]
    [RequireComponent(typeof(LayoutElement))]
    public sealed class KPreferredSizeFitter : LayoutElement
    {
        [SerializeField] private RectTransform _source;
        [SerializeField] private bool _width;
        [SerializeField] private bool _height;

        public override float preferredWidth => _source && _width ? _source.rect.size.x : -1;
        public override float preferredHeight => _source && _height ? _source.rect.size.y : -1;
    }
}