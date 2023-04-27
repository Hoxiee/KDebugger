using UnityEngine;

namespace KDebugger.Core.Styling
{
    public class TestThemeChanger : MonoBehaviour
    {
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