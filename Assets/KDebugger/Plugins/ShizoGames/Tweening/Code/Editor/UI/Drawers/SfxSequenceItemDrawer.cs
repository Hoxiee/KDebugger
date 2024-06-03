using UnityEditor;
using UnityEngine.UIElements;

namespace ShizoGames.Tweening.UI.Drawers
{
    // [CustomPropertyDrawer(typeof(ShizoTweenAnimationUI.SfxSequenceItem))]
    public sealed class SfxSequenceItemDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            return base.CreatePropertyGUI(property);
        }
    }
}