using System;
using System.Collections.Generic;

namespace KDebugger.Systems.CommandSystem
{
    public sealed class KCommandHolder
    {
        private readonly Dictionary<string, Action> _commands = new Dictionary<string, Action>();

        public void Add(string command, Action action)
        {
            command = command.ToLower();
            
            if (_commands.ContainsKey(command)) return;
            
            _commands.Add(command, action);
        }

        public void Remove(string command)
        {
            command = command.ToLower();
            
            if (!_commands.ContainsKey(command)) return;

            _commands.Remove(command);
        }

        public void Clear()
        {
            _commands.Clear();
        }

        public bool TryExecute(string command)
        {
            command = command.ToLower();
            
            var commandExists = Contains(command);
            
            if (commandExists)
            {
                Execute(command);
            }

            return commandExists;
        }

        public void Execute(string command)
        {
            command = command.ToLower();
            
            _commands[command].Invoke();
        }

        public bool Contains(string command)
        {
            command = command.ToLower();
            
            return _commands.ContainsKey(command);
        }
    }
}