using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Settings;
using UnityEngine;

namespace KDebugger.Services.Commands
{
    [CreateAssetMenu(menuName = MenuPaths.DEV_PROVIDERS + "Command Provider", fileName = "Command Provider", order = 111)]
    public sealed class CommandProvider : ScriptableObject
    {
        [SerializeField, ReadOnly] private bool _installed;
        
        [SerializeField] private CommandHolder.Command[] _commands;
        
        public CommandHolder.Command[] Commands => _commands;
        
        private void OnEnable()
        {
            if (_installed) return;
            
            if (KBootSettings.TryGetInstance(out var bootSettings))
            {
                bootSettings.Commands.AddProvider(this);

                _installed = true;
            }
        }
    }
}