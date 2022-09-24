using System;
using System.Collections.Generic;
using Kato.KDebugger.Runtime;
using UnityEngine;

namespace Kato.KDebugger.Tabs.System.Examples
{
    public sealed class KSystemExamples : KExample
    {
        public override void Initialize()
        {
            KDebug.Instance.GetSystem().AddInfoBlock("Example", new List<KInfoEntry>
            {
                KInfoEntry.Label("Label"),
                KInfoEntry.Space(),
                KInfoEntry.Field("Dynamic text", () => TimeSpan.FromSeconds(Time.unscaledTime).ToString("hh':'mm':'ss")),
                KInfoEntry.Field("Static text", "Text")
            }, -1, 0.25f);
        }
    }
}