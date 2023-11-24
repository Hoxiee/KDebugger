using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.EventBus;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Commands
{
#if KDEBUGGER_DEV
    [CreateAssetMenu(menuName = MenuPaths.INTERNAL + "Command Holder", fileName = "Commands", order = MenuPaths.ITEM_ORDER_INTERNAL)]
#endif
    [HideMonoScript]
    public sealed class CommandHolder : DebugScriptableObject, IDebugService
    {
        [Tooltip("List of commands to invoke.")]
        [ListDrawerSettings(AlwaysExpanded = true)]
        [SerializeField] private List<Command> _commands = new List<Command>();
        
#if KDEBUGGER_DEV
        [ReadOnly]
        [ListDrawerSettings(AlwaysExpanded = true, HideAddButton = true, HideRemoveButton = true)]
#else
        [HideInInspector]
#endif
        [SerializeField] private List<CommandProvider> _providers = new List<CommandProvider>();
        
        public Command[] Commands
        {
            get
            {
                var list = new List<Command>(_commands);

                foreach (var provider in _providers)
                {
                    if (provider.Commands != null)
                    {
                        list.AddRange(provider.Commands);
                    }
                }
                
                return list.ToArray();
            }
        }
        
#if UNITY_EDITOR
        internal void Editor_AddProvider(CommandProvider provider)
        {
            if (_providers.Contains(provider)) return;
            
            _providers.Add(provider);
        }
        
        internal void Editor_RemoveNullProviders()
        {
            for (var i = 0; i < _providers.Count; i++)
            {
                if (_providers[i] == null)
                {
                    _providers.RemoveAt(i);
                }
            }
        }
#endif
        
        /// <summary>
        /// Executes a command by alias.
        /// </summary>
        /// <param name="alias">The alias of the command to execute.</param>
        /// <returns>Returns true if a command was executed, otherwise false.</returns>
        public bool Execute(string alias)
        {
            foreach (var command in Commands)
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