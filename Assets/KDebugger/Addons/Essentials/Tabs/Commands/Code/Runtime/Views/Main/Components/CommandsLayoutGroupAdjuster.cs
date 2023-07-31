using KDebugger.Plugins.ShizoGames.ShizoUtility;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Layout;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Responsive.Base;
using UnityEngine;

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

        protected override void Refresh_UseScreenOrientation(ScreenUtility.ScreenOrientation orientation)
        {
            if (!_invert)
            {
                _layoutGroup.ChangeLayoutType(orientation == ScreenUtility.ScreenOrientation.Landscape
                    ? AdvancedLayoutGroup.LayoutGroupType.Horizontal
                    : AdvancedLayoutGroup.LayoutGroupType.Vertical);
            }
            else
            {
                _layoutGroup.ChangeLayoutType(orientation == ScreenUtility.ScreenOrientation.Landscape
                    ? AdvancedLayoutGroup.LayoutGroupType.Vertical
                    : AdvancedLayoutGroup.LayoutGroupType.Horizontal);
            }
        }
    }
}