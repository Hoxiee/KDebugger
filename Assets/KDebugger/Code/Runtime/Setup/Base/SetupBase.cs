using KDebugger.Core;
using KDebugger.Services.Settings;
using UnityEngine;

namespace KDebugger.Setup.Base
{
    [ExecuteInEditMode]
    public abstract class SetupBase<TComponent> : MonoBehaviour where TComponent : Component
    {
        private KSettings _settings;
        private TComponent _component;
        
        protected KSettings Settings => _settings ? _settings : _settings = KBootSettings.CurrentSettings;
        protected TComponent Component => _component ? _component : _component = GetComponent<TComponent>();
        
        private void Awake()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying) return;
#endif
            
            Setup(Component, Settings);
        }

        protected abstract void Setup(TComponent component, KSettings settings);
        
#if UNITY_EDITOR
        private void Update()
        {
            if (Application.isPlaying) return;
            
            var settings = KBootSettings.CurrentSettings;
            
            if (!settings) return;
            if (!settings.UI.Setup.LiveUpdateInEditor) return;
            
            _settings = settings;
            
            Setup(Component, Settings);
        }
#endif
    }
}