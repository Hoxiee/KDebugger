using System;
using System.Collections.Generic;
using UnityEngine;

namespace KDebugger.Packages.Essentials.Tabs.SystemData.Examples
{
    public sealed class KSystemExamples : KExample
    {
        public override void Initialize()
        {
            KDebug.Tabs.GetSystem().AddLabel("Example Label");
            
            KDebug.Tabs.GetSystem().AddInfoBlock("Example Block", new List<KInfoEntry>
            {
                KInfoEntry.Label("Label"),
                KInfoEntry.Space(),
                KInfoEntry.Field("Dynamic text", () => TimeSpan.FromSeconds(Time.unscaledTime).ToString("hh':'mm':'ss")),
                KInfoEntry.Field("Static text", "Text")
            }, -1, 0.5f);
        }
    }
}