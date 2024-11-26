using System;
using System.Linq;
using UnityEngine;

#if UNITY_EDITOR
using NiGames.Essentials;
#endif

namespace NiDebugger.Commands
{
#if NI_DEBUGGER_DEV
    [CreateAssetMenu(menuName = Constants.Menu.INTERNAL + "Command Storage", fileName = "Commands", order = Constants.Menu.Order.INTERNAL)]
#endif
    public sealed class CommandStorage : NiScriptableObject, ICommands
    {
        [Tooltip("List of commands to invoke.")]
        [SerializeField] private Command[] _commands = Array.Empty<Command>();
        
#if !NI_DEBUGGER_DEV
        [HideInInspector]
#endif
        [SerializeField] private CommandProvider[] _providers = Array.Empty<CommandProvider>();
        
        private Command[] _commandsCache;
        
        /// <summary>
        /// Executes a command by alias.
        /// </summary>
        /// <param name="alias">The alias of the command to execute.</param>
        /// <param name="args">Arguments of an executable command.</param>
        /// <returns>Returns true if a command was executed, otherwise false.</returns>
        public bool Execute(string alias, string[] args = null)
        {
            foreach (var command in GetCommands())
            {
                if (string.Equals(command.Alias, alias, StringComparison.OrdinalIgnoreCase))
                {
                    command.Execute(args);
                    
                    return true;
                }
            }
            
            return false;
        }
        
        public Command[] GetCommands()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                _commandsCache = null;
            }
#endif
            
            if (_commandsCache != null) return _commandsCache;
            
            _commandsCache = new Command[_commands.Length + _providers.Sum(provider => provider.Commands.Length)];
            
            var i = 0;
            foreach (var item in _commands)
            {
                _commandsCache[i++] = item;
            }
            foreach (var provider in _providers)
            {
                foreach (var item in provider.Commands)
                {
                    _commandsCache[i++] = item;
                }
            }
            
            return _commandsCache;
        }
    }
}