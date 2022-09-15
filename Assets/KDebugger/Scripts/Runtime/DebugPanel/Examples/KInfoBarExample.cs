using System.Globalization;
using UnityEngine;

namespace Kato.KDebugger.Runtime.DebugPanel.Examples
{
    public sealed class KInfoBarExample : KExample
    {
        public override void Initialize()
        {
            KDebug.Instance.DebugPanel.InfoBar.AddElement("EXAMPLE", 
                () => Time.unscaledTime.ToString(CultureInfo.InvariantCulture));
        }
    }
}