using System;
using System.Diagnostics;
using UnityEditor;
using UnityEngine;

namespace KDebugger.Core
{
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = true)]
    internal sealed class TitleAttribute : PropertyAttribute
    {
        public readonly string Header;
        public readonly string ColorHex;
        public readonly Color Color;
        public readonly float TextHeightIncrease;
        
        public bool DrawLine { get; set; }
        public int LineHeight { get; set; } = 2;
        public Color LineColor { get; set; }
        
        public TitleAttribute(string header, float textHeightIncrease = 0.5f)
        {
            Header = header;
            TextHeightIncrease = Mathf.Max(1, textHeightIncrease);
            
        }
        
        public TitleAttribute(string header, Color color, float textHeightIncrease = 0.5f) : this(header, textHeightIncrease)
        {
            Color = color;
            
            if (Color == Color.clear)
            {
                Color = Color.white;
            }
        }
        
        public TitleAttribute(string header, string color, float textHeightIncrease = 0.5f) : this(header, textHeightIncrease)
        {
            ColorUtility.TryParseHtmlString(color, out Color);
            
            if (Color == Color.clear)
            {
                Color = Color.white;
            }
        }
    }
}