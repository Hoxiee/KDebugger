#if !KDEBUGGER

using System;
using System.Collections.Generic;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Core
{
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

        private static readonly char[] _separators = new char[] { '/' };
        
        public string[] GetSplittedMenuName()
        {
            return !string.IsNullOrWhiteSpace(MenuName)
                ? MenuName.Split(_separators, StringSplitOptions.RemoveEmptyEntries)
                : Array.Empty<string>();
        }
        
        public string GetTypeNameWithoutPath()
        {
            var splittedDisplayName = GetSplittedMenuName();
            return (splittedDisplayName.Length != 0) ? splittedDisplayName[splittedDisplayName.Length - 1] : null;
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
    
    internal sealed class FindAttribute : PropertyAttribute
    {
        public readonly string Name;

        public FindAttribute()
        {
        }
        
        public FindAttribute(string name)
        {
            Name = name;
        }
    }
    
    internal sealed class HideIfAttribute : PropertyAttribute
    {
        public ActionOnConditionFail Action { get; private set; }
        public ConditionOperator Operator { get; private set; }
        public string[] Conditions { get; private set; }
        
        public HideIfAttribute(ActionOnConditionFail action, ConditionOperator conditionOperator, params string[] conditions)
        {
            Action  = action;
            Operator = conditionOperator;
            Conditions = conditions;
        }
        
        public HideIfAttribute(ConditionOperator conditionOperator, params string[] conditions)
        {
            Action  = ActionOnConditionFail.DontDraw;
            Operator = conditionOperator;
            Conditions = conditions;
        }
        
        public HideIfAttribute(ActionOnConditionFail action, string condition)
        {
            Action  = action;
            Operator = ConditionOperator.And;
            Conditions = new string[] { condition };
        }

        public HideIfAttribute(string condition)
        {
            Action  = ActionOnConditionFail.DontDraw;
            Operator = ConditionOperator.And;
            Conditions = new string[] { condition };
        }
    }

    internal sealed class NotNullAttribute : PropertyAttribute
    {
    }
    
    internal sealed class PropertyTypeAttribute : PropertyAttribute
    {
        public readonly Type Type;
        
        public PropertyTypeAttribute(Type type)
        {
            Type = type;
        }
    }

    internal sealed class ReadOnlyAttribute : PropertyAttribute
    {
    }
    
    internal sealed class ShowIfAttribute : PropertyAttribute
    {
        public ActionOnConditionFail Action { get; private set; }
        public ConditionOperator Operator { get; private set; }
        public string[] Conditions { get; private set; }
        
        public ShowIfAttribute(ActionOnConditionFail action, ConditionOperator conditionOperator, params string[] conditions)
        {
            Action  = action;
            Operator = conditionOperator;
            Conditions = conditions;
        }
        
        public ShowIfAttribute(ConditionOperator conditionOperator, params string[] conditions)
        {
            Action  = ActionOnConditionFail.DontDraw;
            Operator = conditionOperator;
            Conditions = conditions;
        }
        
        public ShowIfAttribute(ActionOnConditionFail action, string condition)
        {
            Action  = action;
            Operator = ConditionOperator.And;
            Conditions = new string[] { condition };
        }

        public ShowIfAttribute(string condition)
        {
            Action  = ActionOnConditionFail.DontDraw;
            Operator = ConditionOperator.And;
            Conditions = new string[] { condition };
        }
    }
    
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
    
    [Serializable]
    internal class DropdownList<T> : Dictionary<string, T>
    {
    }
    
    public enum ActionOnConditionFail
    {
        DontDraw,
        JustDisable,
    }

    public enum ConditionOperator
    {
        And,
        Or,
    }
}

#endif
