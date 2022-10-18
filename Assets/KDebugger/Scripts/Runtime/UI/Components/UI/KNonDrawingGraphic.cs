using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.UI.Components.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasRenderer))]
    [AddComponentMenu("KDebugger/UI/K Non Drawing Graphic")]
    public class KNonDrawingGraphic : MaskableGraphic
    {
        public override void SetMaterialDirty()
        {
        }

        public override void SetVerticesDirty()
        {
        }

        protected override void OnPopulateMesh(VertexHelper vh) => vh.Clear();
    }
}