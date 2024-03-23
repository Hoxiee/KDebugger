using System;
using System.Collections.Generic;
using KDebugger.Core;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs.Examples
{
    internal sealed class SystemDataExample : KExample
    {
        public override void Setup()
        {
            KDebug.Tabs.System.AddLabel("Example Label", sortIndex: -256);
            
            KDebug.Tabs.System.AddTextBlock("Example Text Block", new List<TextDataEntry>
            {
                TextDataEntry.Label("Label"),
                TextDataEntry.Space(),
                TextDataEntry.Field("Dynamic text", () => TimeSpan.FromSeconds(Time.unscaledTime).ToString("hh':'mm':'ss")),
                TextDataEntry.Field("Static text", "Text")
            }, hideTitle: false, canAttachOnScreen: true, sortIndex: -255, refreshTime: 0.5f);
        }

        public override void Dispose()
        {
        }
    }
}