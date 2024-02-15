using System;
using System.Linq;
using JetBrains.Annotations;
using KDebugger.Core;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.EventBus;
using KDebugger.Workflow;
using UnityEngine;

#if UNITY_EDITOR
using KDebugger.Plugins.ShizoGames.ShizoUtility;
using System.Diagnostics;
#endif

namespace KDebugger.Services.Commands
{
#if KDEBUGGER_DEV
    [CreateAssetMenu(menuName = MenuPaths.INTERNAL + "Command Holder", fileName = "Commands", order = MenuPaths.ITEM_ORDER_INTERNAL)]
#endif
    public sealed class CommandHolder : DebugScriptableObject, IDebugService
    {
        [Tooltip("List of commands to invoke.")]
        [SerializeField] private Command[] _commands = Array.Empty<Command>();
        
#if !KDEBUGGER_DEV
        [HideInInspector]
#endif
        [SerializeField] private CommandProvider[] _providers = Array.Empty<CommandProvider>();

#if !UNITY_EDITOR
        private Command[] _allCommandsCache;
#endif
        
        public Command[] AllCommands
        {
            get
            {
#if !UNITY_EDITOR
                if (_allCommandsCache != null) 
                {
                    return _allCommandsCache;
                }
                
                _allCommandsCache = new Command[_commands.Length + _providers.Sum(provider => provider.Commands.Length)];
                
                var i = 0;
                foreach (var item in _commands)
                {
                    _allCommandsCache[i++] = item;
                }
                foreach (var provider in _providers)
                {
                    foreach (var item in provider.Commands)
                    {
                        _allCommandsCache[i++] = item;
                    }
                }

                return _allCommandsCache;
#else
                var arr = new Command[_commands.Length + _providers.Sum(provider => provider.Commands.Length)];
                
                var i = 0;
                foreach (var item in _commands)
                {
                    arr[i++] = item;
                }
                foreach (var provider in _providers)
                {
                    foreach (var item in provider.Commands)
                    {
                        arr[i++] = item;
                    }
                }

                return arr;
#endif
            }
        }
        
#if UNITY_EDITOR
        [Conditional("UNITY_EDITOR")]
        [ContextMenu("Update Providers")]
        internal void Editor_UpdateProviders()
        {
            _providers = AssetDatabaseUtility.LoadAllAssetsWithType<CommandProvider>();
        }
#endif
        
        /// <summary>
        /// Executes a command by alias.
        /// </summary>
        /// <param name="alias">The alias of the command to execute.</param>
        /// <returns>Returns true if a command was executed, otherwise false.</returns>
        public bool Execute(string alias)
        {
            foreach (var command in AllCommands)
            {
                if (string.Equals(command.Alias, alias, StringComparison.OrdinalIgnoreCase))
                {
                    command.Execute();
                    
                    return true;
                }
            }
            
            return false;
        }
        
        /// <summary>
        /// Represents a command that can be executed via an alias and calls a specified event on the event bus.
        /// </summary>
        [Serializable]
        public sealed class Command
        {
            [Tooltip("The name of the shortcut, has no functionality, it is only necessary for easy recognition.")]
            [SerializeField] private string _name;
            
            [Tooltip("An alias that is used to call the command via Execute.")]
            [SerializeField] private string _alias;
            
            [Space]
            [Tooltip("The event on the event bus that must be called when the Execute method is triggered.")]
            [SerializeReference, Ref] private IDebugShortcutEvent _event = null;
            
            /// <summary>
            /// Gets the name of the command.
            /// </summary>
            public string Name => _name;
            
            /// <summary>
            /// Gets the alias of the command.
            /// </summary>
            public string Alias => _alias;
            
            [UsedImplicitly]
            [Resolve(true)] private IEventBus _eventBus;
            
            /// <summary>
            /// Executes the command by calling the specified event on the event bus.
            /// </summary>
            public void Execute()
            {
                if (_event == null)
                {
                    KDebug.LogError($"Event \"{_name}\" is empty.", "Shortcuts");
                    
                    return;
                }
                
                this.EnsureServicesWithAttributes();
                _event.EnsureServicesWithAttributes();
                
                _event.Execute();
                _eventBus.Fire(_event.GetType());
            }
        }
    }
}