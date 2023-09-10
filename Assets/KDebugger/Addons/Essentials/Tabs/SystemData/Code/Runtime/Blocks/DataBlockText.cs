using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Styling;
using KDebugger.Services.Styling.Binding;
using KDebugger.Tabs.SystemData.Blocks.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Tabs.SystemData.Blocks
{
    public sealed class DataBlockText : DebugDataBlock
    {
        [ThemeEntrySelector("KDebugger")]
        [SerializeField] private string _labelColorKey = "Colors / Text / Label";

        [Space]
        [SerializeField] private TextMeshProUGUI _text;
        
        public IList<TextDataEntry> Entries { get; private set; } = new List<TextDataEntry>();
        
        private string _labelColorHex = "BCBCBC";

        [Resolve] private ThemeDatabase _themeDatabase;
        
        protected override void Awaked()
        {
            base.Awaked();
            
            OnThemeChanged(_themeDatabase.CurrentTheme);

            _themeDatabase.ThemeChanged += OnThemeChanged;
        }

        protected override void Destroyed()
        {
            _themeDatabase.ThemeChanged -= OnThemeChanged;
        }

        protected override void Refresh()
        {
            _text.SetText(GetValueString());
        }

        protected override void OnPinSetup(DebugDataBlock newBlock)
        {
            var block = (DataBlockText) newBlock;
            
            block.SetupBlock(BlockState.Pin, Title, TitleHidden, 0, RefreshTime);

            block.SetEntries(Entries);

            Debug.Log(Entries, this);
        }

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

            return sb.ToString();
        }
        
        private void OnThemeChanged(Theme obj)
        {
            _labelColorHex = _themeDatabase.CurrentTheme.TryGetBinder<Graphic_ColorBinder>(_labelColorKey, out var binder) 
                ? ColorUtility.ToHtmlStringRGBA(binder.Color) 
                : "BCBCBC";
        }
    }
    
    public static partial class BlockExtensions
    {
        public static void AddTextBlock(this SystemTab.TabAPI tab, string title, IList<TextDataEntry> entries, 
            bool hideTitle = false, int sortIndex = -1, float refreshTime = -1)
        {
            var block = tab.TabInstance.CreateDataBlock<DataBlockText>(title, hideTitle, sortIndex,
                refreshTime);

            block.SetEntries(entries);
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