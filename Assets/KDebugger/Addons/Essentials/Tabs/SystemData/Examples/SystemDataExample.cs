using KDebugger.Core;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs.Examples
{
    internal sealed class SystemDataExample : KExample
    {
        public override void Setup()
        {
            // KDebug.Tabs.GetSystem().AddLabel("Example Label");
            //
            // KDebug.Tabs.GetSystem().AddInfoBlock("Example Block", new List<TextDataEntry>
            // {
            //     KInfoEntry.Label("Label"),
            //     KInfoEntry.Space(),
            //     KInfoEntry.Field("Dynamic text", () => TimeSpan.FromSeconds(Time.unscaledTime).ToString("hh':'mm':'ss")),
            //     KInfoEntry.Field("Static text", "Text")
            // }, -1, 0.5f);
        }

        public override void Dispose()
        {
        }
    }
}