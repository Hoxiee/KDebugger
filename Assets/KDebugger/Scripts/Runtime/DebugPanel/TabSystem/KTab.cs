using UnityEngine;

namespace Kato.KDebugger.Runtime.DebugPanel.TabSystem
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class KTab : MonoBehaviour
    {
        [SerializeField] private string _id;
        [Space]
        [SerializeField] private int _sortIndex = 0;
        [Space]
        [SerializeField] private string _title = string.Empty;
        [SerializeField] private Sprite _icon = null;

        public KTabButton AttachedButton { get; private set; }

        public string Id => _id;
        public int SortIndex => _sortIndex;
        public string Title => _title;
        public Sprite Icon => _icon;

        private KTabControl _tabControl;
        public KTabControl TabControl => _tabControl 
            ? _tabControl 
            : _tabControl = GetComponent<KTabControl>();

        public T GetTabControl<T>() where T : KTabControl
        {
            return (T) TabControl;
        }

        public void Setup(KTabButton button)
        {
            _id = Id.ToLower();
            _title = Title.ToUpper();
            
            gameObject.SetActive(false);
            
            AttachedButton = button;
        }
    }
}
