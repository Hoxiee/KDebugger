using System;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Core.Styling.Binders.Base
{
    public abstract class BaseBinder : DebugBehaviour
    {
        [SerializeField] private Theme.ThemeEntry.DefinitionType _key;
        
        private KSettings _settings;
        protected Theme Theme;
        
        private void Awake()
        {
            _settings = KDebug.Services.Resolve<KSettings>();
            Theme = _settings.UI.Theme;
            
            
            
            Init();
        }

        private void OnDestroy()
        {
            
        }

        protected abstract void Init();
    }
}