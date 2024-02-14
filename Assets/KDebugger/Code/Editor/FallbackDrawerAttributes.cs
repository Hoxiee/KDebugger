#if !KDEBUGGER

using System;
using System.Collections.Generic;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Core
{
    internal sealed class ReadOnlyAttribute : PropertyAttribute { }
    internal sealed class NotNullAttribute : PropertyAttribute { }
    
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    internal sealed class RefAttribute : PropertyAttribute { }
    
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface, AllowMultiple = false, Inherited = false)]
    internal sealed class AddTypeMenuAttribute : Attribute
    {
        public string MenuName { get; }
        public int Order { get; }

        public AddTypeMenuAttribute(string menuName, int order = 0)
        {
            MenuName = menuName;
            Order = order;
        }

        static readonly char[] _separators = new char[] { '/' };

        /// <summary>
        /// Returns the menu name split by the '/' separator.
        /// </summary>
        public string[] GetSplittedMenuName()
        {
            return !string.IsNullOrWhiteSpace(MenuName)
                ? MenuName.Split(_separators, StringSplitOptions.RemoveEmptyEntries)
                : Array.Empty<string>();
        }

        /// <summary>
        /// Returns the display name without the path.
        /// </summary>
        public string GetTypeNameWithoutPath()
        {
            var splittedDisplayName = GetSplittedMenuName();
            return (splittedDisplayName.Length != 0) ? splittedDisplayName[splittedDisplayName.Length - 1] : null;
        }
    }
    
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Class | AttributeTargets.Struct, Inherited = true)]
    internal sealed class ConditionShowAttribute : PropertyAttribute
    {
        public readonly string Condition;
        public readonly bool ShowInInspector = false;

        public ConditionShowAttribute(string condition)
        {
            Condition = condition;
            ShowInInspector = true;
        }

        public ConditionShowAttribute(string condition, bool showInInspector)
        {
            Condition = condition;
            ShowInInspector = !showInInspector;
        }
    }
    
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Class | AttributeTargets.Struct, Inherited = true)]
    internal sealed class ConditionHideAttribute : PropertyAttribute
    {
        public readonly string Condition;
        public readonly bool ShowInInspector = false;

        public ConditionHideAttribute(string condition)
        {
            Condition = condition;
            ShowInInspector = true;
        }
        
        public ConditionHideAttribute(string condition, bool showInInspector)
        {
            Condition = condition;
            ShowInInspector = !showInInspector;
        }
    }
    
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
    
    internal sealed class DropdownAttribute : PropertyAttribute
    {
        public readonly string CollectionName;
        
        public DropdownAttribute(string collectionName)
        {
            CollectionName = collectionName;
        }
    }
    
    [Serializable]
    internal class DropdownList<T> : Dictionary<string, T>
    {
    }
}

#endif
