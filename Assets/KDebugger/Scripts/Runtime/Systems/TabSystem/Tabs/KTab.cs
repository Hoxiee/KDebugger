using KDebugger.Systems.TabSystem.Tabs.Base;
using UnityEngine;

namespace KDebugger.Systems.TabSystem.Tabs
{
    public sealed class KTab : KTabBase
    {
        [SerializeField] private Sprite _icon;

        public Sprite Icon => _icon;

        public KTabButton AttachedButton { get; private set; }

        internal override void Setup(KTabController tabController)
        {
            gameObject.SetActive(false);

            var button = Instantiate(tabController.TabButtonPrefab, tabController.TabButtonsContainer, false);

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
