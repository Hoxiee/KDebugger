using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using JetBrains.Annotations;
using KDebugger.Core;
using KDebugger.Services.Panel.Tabs;
using KDebugger.Tabs;
using KDebugger.Tabs.Commands.Cmd;
using KDebugger.Tabs.Commands.Views.Main;
using NiGames.Essentials;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs
{
    public sealed class CommandsTab : DebugTab, IDebugTabSettings
    {
        public const string RESOURCES_ROOT = "KDebugger/Modules/kdebugger.essentials/Tabs/Commands";
        
        public override string ModuleName => "kdebugger.essentials";
        
        public TabAPI API { get; private set; }
        public DebugTabSettings Settings { get; set; } = new TabSettings();

        [Title("Views")]
        [SerializeField] private CommandsTabMainView _mainView;

        #region Tab Callbacks

        protected override void OnSetup(TabController controller)
        {
            API = new TabAPI(this, (TabSettings)Settings);
        }

        protected override void OnSetupViews()
        {
            _mainView.Setup(this);
        }

        protected override void OnDispose()
        {
        }

        internal override void OnTabEnter()
        {
        }

        internal override void OnTabExit()
        {
        }

        internal override void OnTabReload()
        {
        }

        #endregion

        #region Private API

        // API for use within this class.
        
        

        #endregion

        #region Internal API

        // API used inside the module by other elements of this module,
        // it is recommended to mark all methods in this block with the access modifier internal.
        
        

        #endregion

        [PublicAPI]
        public readonly struct TabAPI
        {
            internal readonly CommandsTab TabInstance;
            internal readonly TabSettings TabSettings;

            public bool Available => (bool)TabInstance;

            internal TabAPI(CommandsTab tab, TabSettings settings)
            {
                TabInstance = tab;
                TabSettings = settings;

                Groups = new GroupsAPI(TabInstance._mainView);
                Cmd = new CmdAPI(TabInstance._mainView);
            }

            // API methods here.
            
            public readonly GroupsAPI Groups;
            public readonly CmdAPI Cmd;

            [PublicAPI]
            public readonly struct GroupsAPI
            {
                private readonly CommandsTabMainView _mainView;

                internal GroupsAPI(CommandsTabMainView mainView)
                {
                    _mainView = mainView;
                }

                public void Show(string group)
                {
                    _mainView.ShowGroup(group);
                }

                public void Hide(string group)
                {
                    _mainView.HideGroup(group);
                }

                public void Remove(string group)
                {
                    _mainView.RemoveGroup(group);
                }

                public bool Has(string group)
                {
                    return _mainView.TryGetGroup(group, out _);
                }
            }

            [PublicAPI]
            public readonly struct CmdAPI
            {
                private readonly CommandsTabMainView _mainView;

                internal CmdAPI(CommandsTabMainView mainView)
                {
                    _mainView = mainView;
                }
                
                public bool Has(DebugCmdData cmd)
                {
                    return _mainView.HasCmd(cmd);
                }

                public bool Has(string title, string group)
                {
                    return _mainView.HasCmd(title, group);
                }

                public IDebugCmd Get(DebugCmdData entry)
                {
                    return _mainView.GetCmd(entry);
                }

                public IDebugCmd Get(string title, string group)
                {
                    return _mainView.GetCmd(title, group);
                }
                
                public bool TryGet(DebugCmdData cmd, out DebugCmdData result)
                {
                    var has = _mainView.HasCmd(cmd);

                    result = has ? _mainView.GetCmd(cmd).Data : default;

                    return has;
                }

                public bool TryGet(string title, string group, out DebugCmdData result)
                {
                    var has = _mainView.HasCmd(title, group);

                    result = has ? _mainView.GetCmd(title, group).Data : default;

                    return has;
                }

                public bool Add(DebugCmdData cmd)
                {
                    return _mainView.AddCmd(cmd);
                }

                public bool Remove(DebugCmdData cmd)
                {
                    return _mainView.RemoveCmd(cmd);
                }

                public bool Remove(string title, string group)
                {
                    return _mainView.RemoveCmd(_mainView.GetCmd(title, group).Data);
                }

                public bool Replace(DebugCmdData cmd, DebugCmdData newCmd)
                {
                    return _mainView.ReplaceCmd(cmd, newCmd);
                }

                public bool Replace(string title, string group, DebugCmdData newCmd)
                {
                    return _mainView.ReplaceCmd(_mainView.GetCmd(title, group).Data, newCmd);
                }

                public bool Rename(DebugCmdData cmd, string newName)
                {
                    return _mainView.RenameCmd(cmd, newName);
                }
                
                public bool Rename(string title, string group, string newName)
                {
                    return _mainView.RenameCmd(_mainView.GetCmd(title, group).Data, newName);
                }
            }
            
            // public void FetchAllCommandAttribute(object obj)
            // {
            //     var attributes = obj.GetType().GetCustomAttributes().ToArray();
            //
            //     foreach (var attr in attributes)
            //     {
            //         if (attr is DebugCmdAttribute debugCmdAttr)
            //         {
            //             // var cmd = DebugCmdData.FromMethod()
            //         }
            //     }
            //     
            //     if (attributes.FirstOrDefault(t => t is DebugCmdAttribute) is DebugCmdAttribute debugCommand)
            //     {
            //         
            //         
            //         return;
            //     }
            //     
            //     var displayName = attributes.FirstOrDefault(t => t is DisplayNameAttribute) as DisplayNameAttribute;
            //     var category = attributes.FirstOrDefault(t => t is CategoryAttribute) as CategoryAttribute;
            // }
            //
            // public void RemoveAllCommandAttribute(object obj)
            // {
            //     var attributes = obj.GetType().GetCustomAttributes();
            // }
        }

        [Serializable]
        internal sealed class TabSettings : DebugTabSettings
        {
            [SerializeField] private bool _collapseGroupsByDefault;
            
            public bool CollapseGroupsByDefault => _collapseGroupsByDefault;
        }
        
        [PublicAPI]
        public static class Const
        {
            internal const string DEFAULT_CMD_CATEGORY = "Default";
            internal const int DEFAULT_CMD_SORT_ORDER = 0;
        }
    }
}

public sealed partial class DebugTabsContainer
{
    private CommandsTab.TabAPI _commands;

    public CommandsTab.TabAPI Commands => !_commands.Available
        ? _commands = Tabs.Has<CommandsTab>()
            ? Tabs.Get<CommandsTab>().API
            : default
        : _commands;
}