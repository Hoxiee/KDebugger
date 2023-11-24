using KDebugger.Services.Settings;
using UnityEngine;

namespace KDebugger.Services.Commands
{
    [CreateAssetMenu(menuName = MenuPaths.DEV_PROVIDERS + "Commands Provider", fileName = "Commands Provider", order = MenuPaths.ITEM_ORDER_DEV)]
    public sealed class CommandProvider : ScriptableObject
    {
        [SerializeField] private CommandHolder.Command[] _commands;
        
        public CommandHolder.Command[] Commands => _commands;

#if UNITY_EDITOR
        private void OnEnable()
        {
            if (KBootSettings.TryGetInstance(out var bootSettings))
            {
                bootSettings.Commands.Editor_AddProvider(this);
            }
        }
        
        private void OnDestroy()
        {
            if (KBootSettings.TryGetInstance(out var bootSettings))
            {
                bootSettings.VisualParameters.Editor_RemoveNullProviders();
            }
        }
#endif
    }
}