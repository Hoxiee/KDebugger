using System;
using KDebugger.Systems.TabSystem.Tabs.Base;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Systems.TabSystem.Tabs
{
    public sealed class KTabExtra : KTabBase
    {
        private Button _attachedButton;

        internal override void Setup(KTabController tabController)
        {
            gameObject.SetActive(false);

            _attachedButton.gameObject.SetActive(true);
        }

        internal override void Uninstall()
        {
            _attachedButton.gameObject.SetActive(false);
        }

        internal override void OnTabEnter()
        {
            _attachedButton.interactable = false;
        }

        internal override void OnTabExit()
        {
            _attachedButton.interactable = true;
        }

        internal void AttachButton(Button button)
        {
            _attachedButton = button;
        }
        
        [Serializable]
        public class ExtraTabDefinition
        {
            [SerializeField] private KTabExtra _tab;
            [SerializeField] private Button _attachedButton;
            
            public KTabExtra Tab => _tab;
            public Button AttachedButton => _attachedButton;
        }
    }
}