using UnityEngine;

namespace NiDebugger.Commands
{
    [CreateAssetMenu(menuName = Constants.Menu.Dev.PROVIDERS + "Command Provider", fileName = "Command Provider", order = Constants.Menu.Order.DEV)]
    public sealed class CommandProvider : ScriptableObject
    {
        [SerializeField] private Command[] _commands;
        
        public Command[] Commands => _commands;
    }
}