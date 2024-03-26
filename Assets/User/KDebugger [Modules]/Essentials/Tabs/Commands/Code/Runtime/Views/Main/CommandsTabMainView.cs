using System.Collections.Generic;
using System.Runtime.CompilerServices;
using KDebugger.Core;
using KDebugger.Services.Panel.Tabs;
using KDebugger.Tabs.Commands.Cmd;
using UnityEngine;

namespace KDebugger.Tabs.Commands.Views.Main
{
    internal sealed class CommandsTabMainView : DebugTabView<CommandsTab>
    {
        [SerializeField] private RectTransform _cmdGroupContainer;
        [SerializeField] private DebugCmdGroup _cmdGroupPrefab;
        
        private readonly Dictionary<string, DebugCmdGroup> _groups = new Dictionary<string, DebugCmdGroup>();

        [Resolve] private DebugCmdHolder _cmdHolder;
        
        protected override void OnSetup()
        {
            if (!_cmdHolder)
            {
                Debug.LogError("Cmd Holder not found");
                
                Destroy(gameObject);
            }
        }

        protected override void Dispose()
        {
        }

        public override void Refresh()
        {
            foreach (var group in _groups)
            {
                group.Value.Refresh();
            }
        }

        [MethodImpl(256)]
        public DebugCmdGroup GetGroup(string group)
        {
            return _groups.TryGetValue(group.ToLower(), out var result) 
                ? result
                : null;
        }

        [MethodImpl(256)]
        public bool TryGetGroup(string groupName, out DebugCmdGroup group)
        {
            return group = GetGroup(groupName);
        }

        [MethodImpl(256)]
        public void ShowGroup(string groupName)
        {
            if (TryGetGroup(groupName, out var group))
            {
                group.gameObject.SetActive(true);
            }
        }

        [MethodImpl(256)]
        public void HideGroup(string groupName)
        {
            if (TryGetGroup(groupName, out var group))
            {
                group.gameObject.SetActive(true);
            }
        }
        
        [MethodImpl(256)]
        public void RemoveGroup(string groupName)
        {
            if (TryGetGroup(groupName, out var group))
            {
                foreach (var cmd in group.Commands.Values)
                {
                    RemoveCmd(cmd.Data);
                }
            }
        }
        
        [MethodImpl(256)]
        public bool HasCmd(DebugCmdData cmd)
        {
            return TryGetGroup(cmd.Group, out var g) && g.TryGetCmd(cmd.Title, out _);
        }

        [MethodImpl(256)]
        public bool HasCmd(string title, string group)
        {
            return TryGetGroup(group, out var g) && g.TryGetCmd(title, out _);
        }

        public IDebugCmd GetCmd(DebugCmdData cmd)
        {
            if (!TryGetGroup(cmd.Group, out var group))
            {
                return null;
            }

            if (!group.Commands.TryGetValue(cmd.Title, out var cmdObj))
            {
                return null;
            }
            
            return cmdObj;
        }

        public IDebugCmd GetCmd(string title, string group)
        {
            if (!TryGetGroup(group, out var g))
            {
                return null;
            }

            if (!g.Commands.TryGetValue(title.ToLower(), out var cmdObj))
            {
                return null;
            }
            
            return cmdObj;
        }

        [MethodImpl(256)]
        public bool AddCmd(DebugCmdData cmd)
        {
            var group = GetOrCreateGroup(cmd.Group);
            
            return group.TryAddCmd(cmd);
        }

        [MethodImpl(256)]
        public bool RemoveCmd(DebugCmdData cmd)
        {
            return TryGetGroup(cmd.Group, out var group) && group.TryRemoveCmd(cmd);
        }

        [MethodImpl(256)]
        public bool ReplaceCmd(DebugCmdData oldCmd, DebugCmdData newCmd)
        {
            return RemoveCmd(oldCmd) && AddCmd(newCmd);
        }

        public bool RenameCmd(DebugCmdData cmd, string newName)
        {
            var cmdObj = GetCmd(cmd);
            
            if (cmdObj == null) return false;
            if (string.IsNullOrEmpty(newName)) return false;
            if (_groups.TryGetValue(cmd.Group, out var group) && group.TryGetCmd(newName, out _)) return false;

            cmdObj.Title = newName;
            Debug.Log(cmdObj.Title);
            
            return true;
        }

        private DebugCmdGroup GetOrCreateGroup(string title)
        {
            if (_groups.TryGetValue(title.ToLower(), out var g))
            {
                return g;
            }

            var group = Instantiate(_cmdGroupPrefab, _cmdGroupContainer, false);
            
            group.Setup(title);
            
            _groups.Add(title.ToLower(), group);
            
            return _groups[title.ToLower()];
        }
    }
}