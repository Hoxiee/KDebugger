using KDebugger.Core;
using KDebugger.Core.ServiceLocator;
using KDebugger.Core.Services.Settings;
using UnityEngine;

namespace KDebugger.Setup.Base
{
    public abstract class SetupBase<TConcrete> : MonoBehaviour where TConcrete : Component
    {
        private KSettings _settings;
        private TConcrete _component;
        
        protected KSettings Settings => _settings ? _settings : _settings = KDebugServices.Resolve<KSettings>();
        protected TConcrete Component => _component ? _component : _component = GetComponent<TConcrete>();
        
        private void Awake()
        {
            Setup();
        }
        
        protected abstract void Setup();
        
#if UNITY_EDITOR
        private KSettings _editorSettings;
        
        private void OnValidate()
        {
            var bootSettings = KBootSettings.GetInstance();
            
            if (!bootSettings) return;
            
            var settings = bootSettings.CurrentSettings;
            
            if (!settings) return;
            if (!settings.UI.Setup.LiveUpdateInEditor) return;
            
            _settings = settings;
            
            Setup();
        }
#endif
    }
}