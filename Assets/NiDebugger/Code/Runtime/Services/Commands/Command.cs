using System;
using System.Runtime.CompilerServices;
using NiGames.Essentials;
using UnityEngine;

namespace NiDebugger.Commands
{
    [Serializable]
    public struct Command
    {
        [Tooltip("The name of the shortcut, has no functionality, it is only necessary for easy recognition.")]
        [SerializeField] private string _name;
        
        [Tooltip("An alias that is used to call the command via Execute.")]
        [SerializeField] private string _alias;
        
        [Tooltip("The event on the event bus that must be called when the Execute method is triggered.")]
        [SerializeReference, Reference] private ICommand _command;
        
        public string Name => _name;
        public string Alias => _alias;
        
        [MethodImpl(256)]
        public void Execute(string[] args)
        {
            _command.Execute(args);
        }
        
        // /// <summary>
        // /// Executes the command by calling the specified event on the event bus.
        // /// </summary>
        // public void Execute()
        // {
        //     if (_event == null)
        //     {
        //         KDebug.LogError($"Event \"{_name}\" is empty.", "Shortcuts");
        //             
        //         return;
        //     }
        //         
        //     this.EnsureServicesWithAttributes();
        //     _event.EnsureServicesWithAttributes();
        //         
        //     _event.Execute();
        //     _eventBus.Fire(_event.GetType());
        // }
    }
}