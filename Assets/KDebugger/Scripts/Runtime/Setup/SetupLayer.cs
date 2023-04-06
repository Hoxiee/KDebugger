using KDebugger.Plugins.ShizoGames.Extensions;
using KDebugger.Services.Settings;
using KDebugger.Setup.Base;
using UnityEngine;

namespace KDebugger.Setup
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MonoBehaviour))]
    [AddComponentMenu("KDebugger/Setup/Setup Layer")]
    public class SetupLayer : SetupBase<MonoBehaviour>
    {
        [SerializeField] private bool _setupForAllChildren;
        
        protected override void Setup(MonoBehaviour component, KSettings settings)
        {
            if (_setupForAllChildren)
            {
                component.gameObject.SetLayerForAllChildren(settings.UI.Setup.Layer);
            }
            else
            {
                component.gameObject.layer = settings.UI.Setup.Layer;
            }
        }
    }
}