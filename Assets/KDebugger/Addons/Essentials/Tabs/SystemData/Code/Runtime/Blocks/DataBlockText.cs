using System;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Styling;
using KDebugger.Services.Styling.Binding;
using KDebugger.Tabs.SystemData.Blocks.Base;
using UnityEngine;

namespace KDebugger.Tabs.SystemData.Blocks
{
    public sealed class DataBlockText : DebugDataBlockWithPin
    {
        [ThemeEntrySelector("KDebugger")]
        [SerializeField] private string _labelColorKey = "Colors / Text / Label";
        
        private string _labelColorHex = "BCBCBC";

        [Resolve] private ThemeDatabase _themeDatabase;
        
        protected override void Awaked()
        {
            OnThemeChanged(_themeDatabase.CurrentTheme);

            _themeDatabase.ThemeChanged += OnThemeChanged;
        }

        protected override void Destroyed()
        {
            _themeDatabase.ThemeChanged -= OnThemeChanged;
        }

        public override void Refresh()
        {
            
        }
        
        private void OnThemeChanged(Theme obj)
        {
            _labelColorHex = _themeDatabase.CurrentTheme.TryGetBinder<Graphic_ColorBinder>(_labelColorKey, out var binder) 
                ? ColorUtility.ToHtmlStringRGBA(binder.Color) 
                : "BCBCBC";
        }
    }
}

// ReSharper disable once CheckNamespace
public readonly struct TextDataEntry
{
    public readonly string Title;

    private readonly Func<object> _getter;

    public object Value => _getter.Invoke();

    public TextDataEntry(string title, Func<object> getter)
    {
        Title = title;
        _getter = getter;
    }

    public TextDataEntry(string title, object value)
    {
        Title = title;
        _getter = () => value;
    }

    public TextDataEntry(Func<object> getter)
    {
        Title = default;
        _getter = getter;
    }

    public TextDataEntry(object value)
    {
        Title = default;
        _getter = () => value;
    }

    #region Static

    public static TextDataEntry Space()
    {
        return new TextDataEntry("");
    }

    public static TextDataEntry Label(Func<object> getter)
    {
        return new TextDataEntry(getter);
    }

    public static TextDataEntry Label(object getter)
    {
        return new TextDataEntry(getter);
    }

    public static TextDataEntry Field(string title, Func<object> getter)
    {
        return new TextDataEntry(title, getter);
    }

    public static TextDataEntry Field(string title, object value)
    {
        return new TextDataEntry(title, value);
    }

    #endregion
}