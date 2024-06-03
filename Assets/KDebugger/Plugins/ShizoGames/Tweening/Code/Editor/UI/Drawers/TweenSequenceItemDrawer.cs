using UnityEditor;
using UnityEngine.UIElements;

namespace ShizoGames.Tweening.UI.Drawers
{
    // [CustomPropertyDrawer(typeof(ShizoTweenAnimationUI.TweenSequenceItem))]
    public sealed class TweenSequenceItemDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            return base.CreatePropertyGUI(property);
        }
    }
}