using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.UI.Components.UI;
using TMPro;
using UnityEngine;

namespace KDebugger.Packages.KDebugger.ControlBar.Tabs.Settings.View.Settings.UI
{
    [DisallowMultipleComponent]
    public sealed class KSettingsGroup : KMonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private KGroupCollapse _groupCollapse;
        [SerializeField] private RectTransform _content;
        
        private readonly IList<KParameterBase> _parameters = new List<KParameterBase>();
        public IReadOnlyList<KParameterBase> Parameters => new ReadOnlyCollection<KParameterBase>(_parameters);
        
        public void Setup(string title, bool collapse = false)
        {
            _titleText.SetText(title);

            _groupCollapse.ToggleCollapsing(collapse);
        }

        public bool AddParameterFromParameterEntry(KParameterEntry entry)
        {
            var paramPrefab = KDebug.InternalSettings.ParameterHolder.GetSuitableParameter(null);

            if (!paramPrefab) return false;

            var param = Instantiate(paramPrefab, _content);
            
            // param.Setup();

            return true;
        }

        public bool RemoveParameter()
        {
            

            return true;
        }
        
        // public bool AddCmdFromCmdEntry(KCmdEntry entry)
        // {
        //     if (string.IsNullOrEmpty(entry.Title) || string.IsNullOrEmpty(entry.Group)) return false;
        //     if (_commands.Any(t => t.CmdEntry.Title == entry.Title && t.CmdEntry.Group == entry.Group)) return false;
        //
        //     var cmd = entry.IsMethod
        //         ? entry.Method.HasParameters
        //             ? KCmdFactory.CreateActionParamsCmd(entry, _content)
        //             : KCmdFactory.CreateActionCmd(entry, _content)
        //         : (KCmdBase) KCmdFactory.CreateDataCmd(entry, _content);
        //
        //     if (!cmd)
        //     {
        //         Debug.LogError($"[KDebugger][Commands] Error when creating \"{entry.Title}\" command in \"{entry.Group}\" group");
        //         
        //         return false;
        //     }
        //
        //     _commands.Add(cmd);
        //
        //     return true;
        // }
        //
        // public bool RemoveCmdFromCmdEntry(KCmdEntry entry)
        // {
        //     var cmd = _commands.First(t => t.CmdEntry.Title == entry.Title && t.CmdEntry.Group == entry.Group);
        //
        //     if (!cmd)
        //     {
        //         Debug.LogError($"[KDebugger][Commands] Can't remove \"{entry.Title}\" command. Command doesn't exist");
        //         
        //         return false;
        //     }
        //
        //     _commands.Remove(cmd);
        //
        //     Destroy(cmd.gameObject);
        //     
        //     return true;
        // }
    }
}