using System;
using JetBrains.Annotations;
using NiDebugger.Shortcuts;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace NiDebugger
{
    internal sealed partial class NiSettings
    {
        [PublicAPI]
        [Serializable]
        public sealed class ShortcutSettings
        {
            [SerializeField] private bool _enable = true;
            [SerializeField] private bool _closePanelOnEscape = true;
            
            [SerializeField] private Shortcut[] _allShortcuts = _default;
            
            public bool Enable => _enable;
            public bool ClosePanelOnEscape => _closePanelOnEscape;
            
            /// <remarks>Setter only for Editor!</remarks>
            public Shortcut[] AllShortcuts
            {
                get => _allShortcuts;
#if UNITY_EDITOR
                internal set => _allShortcuts = value;
#endif
            }

            private static Shortcut[] _default = 
            {
                new(KeyModifier.None, KeyCode.BackQuote, "panel.toggle"),
                new(KeyModifier.None, KeyCode.F5, "panel.reload"),
                
                new(KeyModifier.Alt, KeyCode.Alpha1, "panel.tab.0"),
                new(KeyModifier.Alt, KeyCode.Alpha2, "panel.tab.1"),
                new(KeyModifier.Alt, KeyCode.Alpha3, "panel.tab.2"),
                new(KeyModifier.Alt, KeyCode.Alpha4, "panel.tab.3"),
                new(KeyModifier.Alt, KeyCode.Alpha5, "panel.tab.4"),
                new(KeyModifier.Alt, KeyCode.Alpha6, "panel.tab.5"),
                new(KeyModifier.Alt, KeyCode.Alpha7, "panel.tab.6"),
                new(KeyModifier.Alt, KeyCode.Alpha8, "panel.tab.7"),
                new(KeyModifier.Alt, KeyCode.Alpha9, "panel.tab.8"),
                new(KeyModifier.Alt, KeyCode.Alpha0, "panel.tab.settings"),
                
                new(KeyModifier.Ctrl | KeyModifier.Shift, KeyCode.Q, "action.quit"),
                new(KeyModifier.Ctrl | KeyModifier.Shift, KeyCode.P, "action.pause"),
                new(KeyModifier.Ctrl | KeyModifier.Shift, KeyCode.R, "action.restart"),
                new(KeyModifier.Ctrl | KeyModifier.Alt, KeyCode.C, "action.gc_collect"),
                new(KeyModifier.Ctrl | KeyModifier.Shift, KeyCode.M, "action.hide_debug_ui"),
                new(KeyModifier.Ctrl | KeyModifier.Shift, KeyCode.C, "action.on_screen_log.clear_keyless"),
                
                new(KeyModifier.Ctrl | KeyModifier.Shift, KeyCode.W, "feature.show_wireframes"),
            };
            
#if UNITY_EDITOR
            /// <remarks>Method only for Editor!</remarks>
            internal void RemoveShortcut(Shortcut shortcut)
            {
                ArrayUtility.Remove(ref _allShortcuts, shortcut);
            }
            
            /// <remarks>Method only for Editor!</remarks>
            internal void RestoreDefaultShortcuts()
            {
                _allShortcuts = _default;
            }
#endif
        }
    }
}