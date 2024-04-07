using System;
using System.Reflection;
using KDebugger.Core.Providers;
using KDebugger.Tabs;

// ReSharper disable once CheckNamespace
public readonly struct DebugCmdData
{
    public readonly string Title;
    public readonly string Group;
    public readonly int SortOrder;
    
    public readonly MethodProvider Method;
    public readonly PropertyProvider Property;
    
    public bool IsMethod => Method != null;
    public bool IsProperty => Property != null;
    
    private const BindingFlags BINDING_FLAGS = BindingFlags.Public | BindingFlags.NonPublic | 
                                                       BindingFlags.Static | BindingFlags.Instance;
    
    private DebugCmdData(string title, string group, int sortOrder) : this()
    {
        Title = title;
        Group = group.ToLower();
        SortOrder = sortOrder;
    }
    
    private DebugCmdData(string title, MethodProvider method, string group, int sortOrder)
        : this(title, group, sortOrder)
    {
        Method = method;
    }
    
    private DebugCmdData(string title, PropertyProvider property, string group, int sortOrder)
        : this(title, group, sortOrder)
    {
        Property = property;
    }

    public override bool Equals(object obj)
    {
        return base.Equals(obj);
    }

    public bool Equals(DebugCmdData other)
    {
        return Title == other.Title && 
               Group == other.Group && 
               SortOrder == other.SortOrder && 
               Equals(Method, other.Method) && 
               Equals(Property, other.Property);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Title, Group, SortOrder, Method, Property);
    }

    public static bool operator ==(DebugCmdData data1, DebugCmdData data2)
    {
        return data1.Equals(data2);
    }
    
    public static bool operator !=(DebugCmdData data1, DebugCmdData data2)
    {
        return !data1.Equals(data2);
    }
    
    #region Static
    
    public static DebugCmdData FromMethod(string title, Action action,
        string group = CommandsTab.Const.DEFAULT_CMD_CATEGORY,
        int sortOrder = CommandsTab.Const.DEFAULT_CMD_SORT_ORDER)
    {
        return new DebugCmdData(title, action, group, sortOrder);
    }
    
    public static DebugCmdData FromMethod(string title, MethodProvider method,
        string group = CommandsTab.Const.DEFAULT_CMD_CATEGORY,
        int sortOrder = CommandsTab.Const.DEFAULT_CMD_SORT_ORDER)
    {
        return new DebugCmdData(title, method, group, sortOrder);
    }
    
    public static DebugCmdData FromMethod(string title, object target, MethodInfo method,
        string group = CommandsTab.Const.DEFAULT_CMD_CATEGORY,
        int sortOrder = CommandsTab.Const.DEFAULT_CMD_SORT_ORDER)
    {
        return new DebugCmdData(title, new MethodProvider(target, method), group, sortOrder);
    }
    
    public static DebugCmdData FromMethod(string title, object target, string methodName,
        string group = CommandsTab.Const.DEFAULT_CMD_CATEGORY,
        int sortOrder = CommandsTab.Const.DEFAULT_CMD_SORT_ORDER)
    {
        var method = target.GetType().GetMethod(methodName, BINDING_FLAGS);

        return method != null
            ? new DebugCmdData(title, new MethodProvider(target, method), group, sortOrder)
            : new DebugCmdData($"<s>{title}</s>", new MethodProvider(null, null), group, sortOrder);
    }
    
    public static DebugCmdData FromProperty(string title, PropertyProvider property,
        string group = CommandsTab.Const.DEFAULT_CMD_CATEGORY,
        int sortOrder = CommandsTab.Const.DEFAULT_CMD_SORT_ORDER)
    {
        return new DebugCmdData(title, property, group, sortOrder);
    }
    
    public static DebugCmdData FromProperty<T>(string title, Func<T> getter, Action<T> setter,
        string group = CommandsTab.Const.DEFAULT_CMD_CATEGORY,
        int sortOrder = CommandsTab.Const.DEFAULT_CMD_SORT_ORDER)
    {
        return new DebugCmdData(title, PropertyProvider.FromLambda(getter, setter), group, sortOrder);
    }
    
    public static DebugCmdData FromProperty(string title, object target, string propertyName,
        string group = CommandsTab.Const.DEFAULT_CMD_CATEGORY,
        int sortOrder = CommandsTab.Const.DEFAULT_CMD_SORT_ORDER)
    {
        var property = target.GetType().GetProperty(propertyName, BINDING_FLAGS);
        if (property != null)
        {
            return new DebugCmdData(title, new PropertyProvider(target, property), group, sortOrder);
        }

        var field = target.GetType().GetField(propertyName, BINDING_FLAGS);
        if (field != null)
        {
            return new DebugCmdData(title, new PropertyProvider(field.FieldType,
                () => field.GetValue(target),
                v => field.SetValue(target, v)), group, sortOrder);
        }

        return new DebugCmdData($"<s>{title}</s>", new MethodProvider(null, null), group, sortOrder);
    }
    
    #endregion
}