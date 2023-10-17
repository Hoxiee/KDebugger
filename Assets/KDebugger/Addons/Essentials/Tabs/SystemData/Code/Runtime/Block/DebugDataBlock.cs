using KDebugger.Tabs.SystemData.Block.Contents.Base;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.SystemData.Block
{
    public sealed class DebugDataBlock : DebugBlock
    {
        [Header("Components")]
        [SerializeField] private Button _generalButton;
        [SerializeField] private Image _onScreenStatus;
        
        [Space]
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private RectTransform _separator;
        [SerializeField] private RectTransform _contentPlaceholder;
        
        private bool _isBlockSetup;
        private bool _isContentSetup;
        private float _elapsedTime;
        private DataBlockContentBase _content;
        
        public DebugDataBlockOnScreen OnScreenBlock { get; set; }
        
        public bool TitleHidden { get; private set; }
        
        public string TitleText => _titleText.text;
        
        protected override void Awaked()
        {
            _onScreenStatus.gameObject.SetActive(false);
        }
        
        protected override void Started()
        {
            _generalButton.onClick.AddListener(ChangeOnScreenBlockStatus);
        }
        
        protected override void Destroyed()
        {
            if (OnScreenBlock && OnScreenBlock.gameObject.activeSelf)
            {
                Destroy(OnScreenBlock.gameObject);
            }
        }
        
        internal void SetupBlock(string title, bool hideTitle = false, bool canAttachOnScreen = true, int sortIndex = -1)
        {
            if (_isBlockSetup) return;
            
            gameObject.name = $"[Block] {title}";
            
            TitleHidden = hideTitle;
            
            _titleText.SetText(title);
            
            _titleText.gameObject.SetActive(!TitleHidden);
            _separator.gameObject.SetActive(!TitleHidden);

            _generalButton.interactable = canAttachOnScreen;
            
            SortIndex = sortIndex;
            
            _isBlockSetup = true;
        }
        
        internal T CreateContent<T>(T prefab, float refreshTime = -1) where T : DataBlockContentBase
        {
            if (!_isBlockSetup) return null;
            if (_isContentSetup) return null;
            
            var content = Instantiate(prefab, _contentPlaceholder.parent);
            var siblingIndex = _contentPlaceholder.GetSiblingIndex();
            
            Destroy(_contentPlaceholder.gameObject);
            
            _contentPlaceholder = null;
            
            content.name = "Content";
            content.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1;
            content.transform.SetSiblingIndex(siblingIndex);
            
            content.RefreshTime = refreshTime;
            
            if (refreshTime > -1)
            {
                gameObject.AddComponent<Canvas>();
                
                var raycaster = gameObject.AddComponent<GraphicRaycaster>();

                raycaster.ignoreReversedGraphics = true;
                raycaster.blockingObjects = GraphicRaycaster.BlockingObjects.None;
                raycaster.blockingMask = int.MaxValue;
            }
            
            _content = content;
            
            _isContentSetup = true;
            
            return content;
        }

        public void RefreshContent()
        {
            _content.Refresh();
        }

        private void ChangeOnScreenBlockStatus()
        {
            EnsureOnScreenBlock();

            var value = !OnScreenBlock.gameObject.activeSelf;

            _onScreenStatus.gameObject.SetActive(value);
            
            OnScreenBlock.gameObject.SetActive(value);
        }
        
        private void ChangeOnScreenBlockStatus(bool active)
        {
            EnsureOnScreenBlock();
            
            OnScreenBlock.gameObject.SetActive(active);

            _onScreenStatus.gameObject.SetActive(active);
        }
        
        private void EnsureOnScreenBlock()
        {
            if (OnScreenBlock) return;
            
            OnScreenBlock = Instantiate(
                KDebug.Tools.SystemData.TabInstance.DataBlockOnScreenPrefab, 
                KDebug.Tools.SystemData.TabInstance.PinArea);
            
            OnScreenBlock.SetupBlock(this, _content);
            
            OnScreenBlock.gameObject.name = name;
            OnScreenBlock.gameObject.SetActive(false);
        }
    }
}