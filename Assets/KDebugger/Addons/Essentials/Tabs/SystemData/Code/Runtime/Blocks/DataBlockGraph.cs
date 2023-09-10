using System;
using KDebugger.Tabs.SystemData.Blocks.Base;

namespace KDebugger.Tabs.SystemData.Blocks
{
    public sealed class DataBlockGraph : DebugDataBlock
    {
        protected override void Refresh()
        {
            
        }

        protected override void OnPinSetup(DebugDataBlock newBlock)
        {
            var block = (DataBlockText) newBlock;
            
            block.SetupBlock(BlockState.Pin, Title, TitleHidden, 0, RefreshTime);
            
            
        }
    }
    
    public static partial class BlockExtensions
    {
        public static void AddGraphBlock(this SystemTab.TabAPI tab, string title,
            Func<string> textValueGetter, Func<float> valueGetter, 
            bool hideTitle = false, int sortIndex = -1, float step = 0.25f)
        {
            // var block = tab.TabInstance.CreateDataBlock<DataBlockGraph>(title, hideTitle, sortIndex, step);
            //
            // block.SetData(textValueGetter, valueGetter);
        }
    }
}