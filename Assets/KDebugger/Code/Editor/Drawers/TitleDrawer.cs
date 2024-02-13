using KDebugger.Core;
using UnityEditor;
using UnityEngine;

namespace KDebugger.Editor.Drawers
{
    [CustomPropertyDrawer(typeof(TitleAttribute))]
    internal sealed class TitleDrawer : DecoratorDrawer
    {
        private const int SPACE_BEFORE_TITLE = 9;
        private const int SPACE_BEFORE_LINE = 2;

        public override void OnGUI(Rect position)
        {
            var attr = (TitleAttribute)attribute;
            
            var titleRect = new Rect(position)
            {
                y = position.y + SPACE_BEFORE_TITLE,
                height = EditorGUIUtility.singleLineHeight,
            };

            var lineRect = new Rect(position)
            {
                y = titleRect.yMax + SPACE_BEFORE_LINE,
                height = attr.LineHeight,
            };
            
            var style = new GUIStyle(EditorStyles.label)
            {
                richText = true,
                fontStyle = FontStyle.Bold,
            };
            
            var label = new GUIContent(attr.Header);
            
            var cachedColor = GUI.color;
            var newColor = attr.Color != Color.clear ? attr.Color : Color.white;
            
            GUI.color = newColor;

            GUI.Label(titleRect, label, style);
            
            if (attr.DrawLine)
            {
                var lineColor = attr.LineColor == Color.clear
                    ? EditorGUIUtility.isProSkin
                        ? new Color(.3f, .3f, .3f, 1)
                        : new Color(.7f, .7f, .7f, 1f)
                    : attr.LineColor; 
                
                EditorGUI.DrawRect(lineRect, lineColor);
            }
            
            GUI.color = cachedColor;
        }
        
        public override float GetHeight()
        {
            var attr = (TitleAttribute)attribute;

            return SPACE_BEFORE_TITLE + EditorGUIUtility.singleLineHeight + SPACE_BEFORE_LINE + attr.LineHeight;
        }
    }
}