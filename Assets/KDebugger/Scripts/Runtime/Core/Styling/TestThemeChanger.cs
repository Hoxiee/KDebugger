using KDebugger.Plugins.TriInspector;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Core.Styling
{
    [DeclareBoxGroup("Gr")]
    public class TestThemeChanger : DebugBehaviour
    {
        [SerializeField] private bool _bool1;
        [SerializeField] private bool _bool2;
        
        [Group("Gr")]
        [ShowIf(nameof(_bool1))]
        [SerializeField] private string _test1;
        
        [Group("Gr")]
        [ShowIf(nameof(_bool2))]
        [SerializeField] private string _test2;
        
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