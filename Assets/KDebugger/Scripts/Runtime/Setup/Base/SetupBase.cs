using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Settings;
using UnityEngine;

namespace KDebugger.Setup.Base
{
    [ExecuteInEditMode]
    public abstract class SetupBase<TConcrete> : MonoBehaviour where TConcrete : Component
    {
        private KSettings _settings;
        private TConcrete _component;
        
        protected KSettings Settings => _settings ? _settings : _settings = KDebugServices.Resolve<KSettings>();
        protected TConcrete Component => _component ? _component : _component = GetComponent<TConcrete>();
        
#if !UNITY_EDITOR
        private void Awake()
        {
            Setup(Component, Settings);
        }
#endif
        
        protected abstract void Setup(TConcrete component, KSettings settings);
        
#if UNITY_EDITOR
        private void Update()
        {
            if (Application.isPlaying) return;
            
            var bootSettings = KBootSettings.GetInstance();
            
            if (!bootSettings) return;
            
            var settings = bootSettings.CurrentSettings;
            
            if (!settings) return;
            if (!settings.UI.Setup.LiveUpdateInEditor) return;
            
            _settings = settings;
            
            Setup(Component, Settings);
        }
#endif
    }
}