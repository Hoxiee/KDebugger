using System;
using KDebugger.Core;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Styling.Binding;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Styling
{
    public class TestThemeSwitcher : DebugBehaviour
    {
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                KDebug.Services.Resolve<ThemeDatabase>().TrySetTheme("Default Dark Theme");
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                KDebug.Services.Resolve<ThemeDatabase>().TrySetTheme("Test");
            }
        }
    }
}