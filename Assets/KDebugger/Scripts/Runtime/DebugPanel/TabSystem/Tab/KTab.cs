using UnityEngine;

namespace KDebugger.DebugPanel.TabSystem.Tab
{
    public sealed class KTab : KTabBase
    {
        [SerializeField] private Sprite _icon;

        public Sprite Icon => _icon;

        public KTabButton AttachedButton { get; private set; }

        private static KTabButton _tabButtonPrefab;
        private static KTabButton TabButtonPrefab => _tabButtonPrefab
            ? _tabButtonPrefab
            : _tabButtonPrefab = Resources.Load<KTabButton>(KDebugConst.TabButtonPath);

        internal override void Setup(KTabController tabController)
        {
            gameObject.SetActive(false);

            var button = Instantiate(TabButtonPrefab, tabController.TabButtonsContainer, false);

            button.Setup(this, Title, Icon);

            AttachedButton = button;
        }

        internal override void Uninstall()
        {
            Destroy(AttachedButton.gameObject);
        }

        internal override void OnTabEnter()
        {
            AttachedButton.SetInteractable(false);
        }

        internal override void OnTabExit()
        {
            AttachedButton.SetInteractable(true);
        }
    }
}
