using System.Collections.Generic;
using KDebugger.Core.Components;
using KDebugger.Tabs.Commands.Cmd;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;
    
namespace KDebugger.Tabs.Commands.Views.Main
{
    [DisallowMultipleComponent]
    internal sealed class DebugCmdGroup : DebugBehaviour
    {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private GroupCollapse _groupCollapse;
        [SerializeField] private RectTransform _content;
        
        public GroupCollapse GroupCollapse => _groupCollapse;
        
        private readonly Dictionary<string, IDebugCmd> _commands = new Dictionary<string, IDebugCmd>();
        
        public IReadOnlyDictionary<string, IDebugCmd> Commands => _commands;

        private DebugCmdHolder _cmdHolder;
        
        public void Setup(string title, bool? collapse = null)
        {
            name = string.Format("[Group] {0}", title);
            
            _titleText.SetText(title.ToUpper());
            
            _groupCollapse.ToggleCollapsing(collapse ?? KDebug.Tabs.Commands.TabSettings.CollapseGroupsByDefault);
        }

        protected override void Awaked()
        {
        }

        public void Refresh()
        {
            foreach (var cmd in _commands.Values)
            {
                cmd.Refresh();
            }
        }
        
        public bool TryAddCmd(DebugCmdData data)
        {
            if (data.Equals(default)) return false;
            if (string.IsNullOrEmpty(data.Title) || string.IsNullOrEmpty(data.Group)) return false;
            if (_commands.ContainsKey(data.Title.ToLower())) return false;

            _cmdHolder ??= KDebug.Services.Resolve<DebugCmdHolder>();
            
            var cmd = _cmdHolder.CreateCmd(data, _content);
            
            if (cmd.Equals(default))
            {
                KDebug.LogError($"Error when creating \"{data.Title}\" command in \"{data.Group}\" group", "Commands");
    
                return false;
            }
            
            _commands.Add(data.Title.ToLower(), cmd);
            
            return true;
        }

        public bool TryRemoveCmd(DebugCmdData data)
        {
            if (_commands.TryGetValue(data.Title.ToLower(), out var cmd))
            {
                cmd.Dispose();

                return true;
            }

            return false;
        }

        public bool TryGetCmd(string title, out DebugCmdData data)
        {
            if (!_commands.TryGetValue(title.ToLower(), out var cmd))
            {
                data = default;

                return false;
            }
            
            data = cmd.Data;

            return true;
        }
    }
}