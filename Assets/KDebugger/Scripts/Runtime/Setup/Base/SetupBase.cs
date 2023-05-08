using KDebugger.Core;
using KDebugger.Services.Settings;
using UnityEngine;

namespace KDebugger.Setup.Base
{
    [ExecuteInEditMode]
    public abstract class SetupBase<TConcrete> : MonoBehaviour where TConcrete : Component
    {
        private KSettings _settings;
        private TConcrete _component;
        
        protected KSettings Settings => _settings ? _settings : _settings = KDebug.Services.Resolve<KSettings>();
        protected TConcrete Component => _component ? _component : _component = GetComponent<TConcrete>();
        
        private void Awake()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying) return;
#endif
            
            Setup(Component, Settings);
        }

        protected abstract void Setup(TConcrete component, KSettings settings);
        
#if UNITY_EDITOR
        private void Update()
        {
            if (Application.isPlaying) return;
            
            if (!KBootSettings.TryGetInstance(out var bootSettings)) return;
            
            var settings = bootSettings.CurrentSettings;
            
            if (!bootSettings.CurrentSettings) return;
            if (!bootSettings.CurrentSettings.UI.Setup.LiveUpdateInEditor) return;
            
            _settings = settings;
            
            Setup(Component, Settings);
        }
#endif
    }
}