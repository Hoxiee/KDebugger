using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.EventBus;
using KDebugger.Services.Logger;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Commands
{
#if KDEBUGGER_DEV
    [CreateAssetMenu(menuName = MenuPaths.INTERNAL + "Command Holder", fileName = "Commands", order = 111)]
#endif
    [HideMonoScript]
    public sealed class CommandHolder : DebugScriptableObject, IDebugService
    {
        [Tooltip("List of commands to invoke.")]
        [ListDrawerSettings(AlwaysExpanded = true)]
        [SerializeField] private List<Command> _commands = new List<Command>();

        /// <summary>
        /// Executes a command by alias.
        /// </summary>
        /// <param name="alias">The alias of the command to execute.</param>
        /// <returns>Returns true if a command was executed, otherwise false.</returns>
        public bool Execute(string alias)
        {
            foreach (var command in _commands)
            {
                if (string.Equals(command.Alias, alias, StringComparison.OrdinalIgnoreCase))
                {
                    command.Execute();
                    
                    return true;
                }
            }
            
            return false;
        }
        
        public Command[] GetCommands()
        {
            return _commands.ToArray();
        }
        
        /// <summary>
        /// Represents a command that can be executed via an alias and calls a specified event on the event bus.
        /// </summary>
        [Serializable]
        [DeclareFoldoutGroup("Foldout", Title = "$" + nameof(_name))]
        public sealed class Command
        {
            [GroupNext("Foldout")]
            [Tooltip("The name of the shortcut, has no functionality, it is only necessary for easy recognition.")]
            [SerializeField] private string _name;
            
            [Tooltip("An alias that is used to call the command via Execute.")]
            [SerializeField] private string _alias;
            
            [Space]
            [Tooltip("The event on the event bus that must be called when the Execute method is triggered.")]
            [SerializeReference] private IDebugShortcutEvent _event = null;
            
            /// <summary>
            /// Gets the name of the command.
            /// </summary>
            public string Name => _name;
            
            /// <summary>
            /// Gets the alias of the command.
            /// </summary>
            public string Alias => _alias;
            
            [UsedImplicitly]
            [Resolve(true)] private IDebugLogger _logger;
            
            [UsedImplicitly]
            [Resolve(true)] private IEventBus _eventBus;
            
            /// <summary>
            /// Executes the command by calling the specified event on the event bus.
            /// </summary>
            public void Execute()
            {
                this.EnsureServicesWithAttributes();
                
                if (_event == null)
                {
                    _logger.LogError($"Shortcut event \"{_name}\" is empty.");
                    
                    return;
                }
                
                _event.Execute();
                _eventBus.Fire(_event.GetType());
            }
        }
    }
}