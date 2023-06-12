using KDebugger.Plugins.ShizoGames.ShizoExtensions;
using KDebugger.Services.Settings;
using KDebugger.Setup.Base;
using UnityEngine;

namespace KDebugger.Setup
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MonoBehaviour))]
    [AddComponentMenu(MenuPaths.SETUP + "Setup Layer")]
    public class SetupLayer : SetupBase<MonoBehaviour>
    {
        [SerializeField] private bool _setupForAllChildren;
        
        public bool SetupForAllChildren
        {
            get => _setupForAllChildren;
            set
            {
                if (value)
                {
                    Setup(Component, Settings);
                }
                
                _setupForAllChildren = value;
            }
        }
        
        private void OnTransformChildrenChanged()
        {
            if (_setupForAllChildren)
            {
                Setup(Component, Settings);
            }
        }
        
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