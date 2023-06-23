using System;
using KDebugger.Addons.Essentials.Tabs.SystemData.Blocks.Base;
using UnityEngine.EventSystems;

namespace KDebugger.Addons.Essentials.Tabs.SystemData.Blocks
{
    public sealed class DataBlockText : DebugDataBlockWithPin
    {
        protected override void OnSelected(BaseEventData eventData)
        {
            
        }

        protected override void OnClicked(PointerEventData eventData)
        {
            
        }

        protected override void OnSubmitted(BaseEventData eventData)
        {
            
        }
    }
    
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
}