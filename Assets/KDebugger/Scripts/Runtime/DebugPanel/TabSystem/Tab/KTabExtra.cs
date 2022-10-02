using UnityEngine.UI;

namespace KDebugger.DebugPanel.TabSystem.Tab
{
    public sealed class KTabExtra : KTabBase
    {
        private Button _attachedButton;

        internal override void Setup(KTabController tabController)
        {
            gameObject.SetActive(false);

            _attachedButton.targetGraphic.enabled = true;
        }

        internal override void Uninstall()
        {
            _attachedButton.targetGraphic.enabled = false;
        }

        internal override void OnTabEnter()
        {
            _attachedButton.interactable = false;
        }

        internal override void OnTabExit()
        {
            _attachedButton.interactable = true;
        }

        public void AttachButton(Button button)
        {
            _attachedButton = button;
        }
    }
}