using UnityEditor;
using UnityEngine.UIElements;

namespace ShizoGames.Tweening.UI.Drawers
{
    // [CustomPropertyDrawer(typeof(ShizoTweenAnimationUI.BlockInputSequenceItem))]
    public sealed class BlockInputSequenceItemDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            return base.CreatePropertyGUI(property);
        }
    }
}