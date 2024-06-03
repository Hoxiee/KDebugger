using UnityEditor;
using UnityEngine.UIElements;

namespace ShizoGames.Tweening.UI.Drawers
{
    // [CustomPropertyDrawer(typeof(ShizoTweenAnimationUI.WaitSequenceItem))]
    public sealed class WaitSequenceItemDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            return base.CreatePropertyGUI(property);
        }
    }
}