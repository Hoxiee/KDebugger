using UnityEditor;
using UnityEngine.UIElements;

namespace ShizoGames.Tweening.UI.Drawers
{
    // [CustomPropertyDrawer(typeof(ShizoTweenAnimationUI.SetActiveSequenceItem))]
    public sealed class SetActiveSequenceItemDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            return base.CreatePropertyGUI(property);
        }
    }
}