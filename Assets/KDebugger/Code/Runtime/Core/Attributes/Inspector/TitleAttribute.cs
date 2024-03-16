using System;
using System.Diagnostics;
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

        public bool DrawLine { get; set; } = true;
        public int LineHeight { get; set; } = 2;
        public Color LineColor { get; set; } = Color.white;
        
        public TitleAttribute(string header)
        {
            Header = header;
        }
        
        public TitleAttribute(string header, Color color) : this(header)
        {
            Color = color;
            
            if (Color == Color.clear)
            {
                Color = Color.white;
            }
        }
        
        public TitleAttribute(string header, string color) : this(header)
        {
            ColorUtility.TryParseHtmlString(color, out Color);
            
            if (Color == Color.clear)
            {
                Color = Color.white;
            }
        }
    }
}