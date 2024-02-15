using UnityEngine;

namespace KDebugger.Services.Commands
{
    [CreateAssetMenu(menuName = MenuPaths.DEV_PROVIDERS + "Command Provider", fileName = "Command Provider", order = MenuPaths.ITEM_ORDER_DEV)]
    public sealed class CommandProvider : ScriptableObject
    {
        [SerializeField] private CommandHolder.Command[] _commands;
        
        public CommandHolder.Command[] Commands => _commands;
    }
}