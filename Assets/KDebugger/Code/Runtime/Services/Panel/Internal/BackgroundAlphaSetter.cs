using KDebugger.Services.Settings;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Panel.Internal
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class BackgroundAlphaSetter : DebugBehaviour
    {
        private KSettings _settings;
        
        protected override void Awaked()
        {
            _settings = KDebug.Services.Resolve<KSettings>();
            
            var group = GetComponent<CanvasGroup>();

            group.alpha = _settings.UI.Styling.BackgroundAlpha;
        }
    }
}