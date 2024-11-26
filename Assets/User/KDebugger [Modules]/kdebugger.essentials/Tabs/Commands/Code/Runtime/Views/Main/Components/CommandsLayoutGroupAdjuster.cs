using NiGames.ComponentsForUGUI.Layout;
using NiGames.ComponentsForUGUI.Responsive.Base;
using UnityEngine;
using ScreenOrientation = NiGames.Essentials.ScreenOrientation;

namespace KDebugger.Tabs.Commands.Views.Main.Components
{
    [RequireComponent(typeof(AdvancedLayoutGroup))]
    public sealed class CommandsLayoutGroupAdjuster : KResponsive
    {
        [SerializeField] private bool _invert;
        
        private AdvancedLayoutGroup _layoutGroup;

        private void Awake()
        {
            _layoutGroup = GetComponent<AdvancedLayoutGroup>();
            
            SetRefreshMode(RefreshMode.UseScreenOrientation);
        }

        protected override void Refresh_Default()
        {
            _refreshMode = RefreshMode.UseScreenOrientation;
        }

        protected override void Refresh_UseScreenOrientation(ScreenOrientation orientation)
        {
            if (!_invert)
            {
                _layoutGroup.ChangeLayoutType(orientation == ScreenOrientation.Landscape
                    ? AdvancedLayoutGroup.LayoutGroupType.Horizontal
                    : AdvancedLayoutGroup.LayoutGroupType.Vertical);
            }
            else
            {
                _layoutGroup.ChangeLayoutType(orientation == ScreenOrientation.Landscape
                    ? AdvancedLayoutGroup.LayoutGroupType.Vertical
                    : AdvancedLayoutGroup.LayoutGroupType.Horizontal);
            }
        }
    }
}