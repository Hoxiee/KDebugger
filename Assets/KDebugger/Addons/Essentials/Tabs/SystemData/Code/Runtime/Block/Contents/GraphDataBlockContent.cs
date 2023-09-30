using System;
using JetBrains.Annotations;
using KDebugger.Tabs;
using KDebugger.Tabs.SystemData.Block.Contents;
using KDebugger.Tabs.SystemData.Block.Contents.Base;

namespace KDebugger.Tabs.SystemData.Block.Contents
{
    public sealed class GraphDataBlockContent : DataBlockContentBase
    {
        private Func<string> _textValueGetter;
        private Func<float> _valueGetter;
        
        public override void Refresh()
        {
            
        }
        
        public override void OnAttachToScreen(DataBlockContentBase attachedBlockContent)
        {
            var content = (GraphDataBlockContent) attachedBlockContent;
            
            content.SetData(content._textValueGetter, content._valueGetter);

            RefreshTime = content.RefreshTime;
        }

        [PublicAPI]
        public void SetData(Func<string> textValueGetter, Func<float> valueGetter)
        {
            _textValueGetter = textValueGetter;
            _valueGetter = valueGetter;
        }
    }
}

// ReSharper disable once CheckNamespace
public static partial class DataBlockExtensions
{
    public static void AddGraphBlock(this SystemTab.TabAPI tab, string title,
        Func<string> textValueGetter, Func<float> valueGetter, 
        bool hideTitle = false, bool canAttachOnScreen = true, int sortIndex = -1, float step = 0.25f)
    {
        var (_, content) = tab.TabInstance.CreateDataBlock<GraphDataBlockContent>(title, hideTitle, canAttachOnScreen, sortIndex, step);
            
        content.SetData(textValueGetter, valueGetter);
    }
}