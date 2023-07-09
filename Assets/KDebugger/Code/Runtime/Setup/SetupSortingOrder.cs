using KDebugger.Services.Settings;
using KDebugger.Setup.Base;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Setup
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MaskableGraphic))]
    [AddComponentMenu(MenuPaths.SETUP + "Setup Sorting Order")]
    public class SetupSortingOrder : SetupBase<MaskableGraphic>
    {
        [SerializeField] private int _increment;
        
        protected override void Setup(MaskableGraphic component, KSettings settings)
        {
            
            // Component.sortingOrder = Settings.UI.Setup.Graphic.SortingOrder + _increment;
        }
    }
}