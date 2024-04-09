using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JetBrains.Annotations;
using KDebugger.Core;
using KDebugger.Services.Styling;
using KDebugger.Services.Styling.Binding;
using KDebugger.Tabs;
using KDebugger.Tabs.SystemData.Block.Contents;
using KDebugger.Tabs.SystemData.Block.Contents.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Tabs.SystemData.Block.Contents
{
    public sealed class TextDataBlockContent : DataBlockContentBase
    {
        [SerializeField] private TextMeshProUGUI _text;
        
        [Space]
        [ThemeEntrySelector]
        [SerializeField] private string _labelColorThemeKey = "Colors / Text / Label";
        
        private string _labelColorHex = "BCBCBC";
        
        public IList<TextDataEntry> Entries { get; private set; } = new List<TextDataEntry>();
        
        protected override void Awaked()
        {
            OnThemeChanged(KBootSettings.ThemeDatabase.CurrentTheme);

            KBootSettings.ThemeDatabase.ThemeChanged += OnThemeChanged;
        }

        protected override void Destroyed()
        {
            KBootSettings.ThemeDatabase.ThemeChanged -= OnThemeChanged;
        }
        
        public override void Refresh()
        {
            _text.SetText(GetValueString());
        }
        
        public override void OnAttachToScreen(DataBlockContentBase attachedBlockContent)
        {
            var content = (TextDataBlockContent) attachedBlockContent;

            SetEntries(content.Entries);

            RefreshTime = content.RefreshTime;
        }
        
        [PublicAPI]
        public void SetEntries(IList<TextDataEntry> entries)
        {
            Entries = entries;
            
            Refresh();
        }
        
        public string GetValueString()
        {
            var sb = new StringBuilder();

            var maxTitleLength = Entries
                .Where(info => !string.IsNullOrEmpty(info.Title))
                .Select(info => info.Title.Length)
                .Prepend(0).Max();
            maxTitleLength += 2;

            for (var i = 0; i < Entries.Count; i++)
            {
                var info = Entries[i];
                var value = info.Value;

                if (i > 0) sb.AppendLine();

                if (!string.IsNullOrEmpty(info.Title))
                {
                    sb.Append($"<color=#{_labelColorHex}>{info.Title}:</color>");

                    for (var j = info.Title.Length; j < maxTitleLength; j++)
                    {
                        sb.Append(' ');
                    }
                }

                sb.Append(value is bool b ? b ? "<sprite=1>" : "<sprite=0>" : value);
            }

            var text = sb.ToString();

            sb.Clear();
            
            return text;
        }
        
        private void OnThemeChanged(Theme theme)
        {
            _labelColorHex = KBootSettings.ThemeDatabase.CurrentTheme.TryGetBinder<Graphic_ColorBinder>(_labelColorThemeKey, out var binder) 
                ? ColorUtility.ToHtmlStringRGBA(binder.Color) 
                : "BCBCBC";
        }
    }
}

// ReSharper disable once CheckNamespace
public static partial class DataBlockExtensions
{
    public static void AddTextBlock(this SystemTab.TabAPI tab, string title, IList<TextDataEntry> entries, 
        bool hideTitle = false, bool canAttachOnScreen = true, int sortIndex = -1, float refreshTime = -1)
    {
        var (_, content) = tab.TabInstance.CreateDataBlock<TextDataBlockContent>(
            title, hideTitle, canAttachOnScreen, sortIndex, refreshTime);
            
        content.SetEntries(entries);
    }
}

[PublicAPI]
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