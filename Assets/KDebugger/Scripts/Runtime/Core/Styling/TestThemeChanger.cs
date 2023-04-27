using KDebugger.Plugins.TriInspector;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Core.Styling
{
    [DeclareFoldoutGroup("Test", HeaderColor = "red", TitleColor = "cyan")]
    public class TestThemeChanger : DebugBehaviour
    {
        [SerializeField] private bool _show1;
        [SerializeField] private bool _show2;
        
        [Group("Test")]
        [ShowIf(nameof(_show1))]
        [SerializeField] private string _value1;
        
        [Group("Test")]
        [ShowIf(nameof(_show2))]
        [SerializeField] private string _value2;
        
        [SerializeField] private Theme _theme1;
        [SerializeField] private Theme _theme2;
        
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                KDebug.Services.Resolve<ThemeDatabase>().TrySetTheme(_theme1);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                KDebug.Services.Resolve<ThemeDatabase>().TrySetTheme(_theme2);
            }
        }
    }
}