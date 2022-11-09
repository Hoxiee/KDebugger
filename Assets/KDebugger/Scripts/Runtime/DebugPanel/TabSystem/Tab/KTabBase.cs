using UnityEngine;

namespace KDebugger.DebugPanel.TabSystem.Tab
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public abstract class KTabBase : MonoBehaviour
    {
        [SerializeField] private string _id;
        [SerializeField] private int _sortIndex;
        [Space]
        [SerializeField] private string _title = string.Empty;

        public string Id
        {
            get => _id;
            protected set => _id = value.ToLower();
        }
        
        public int SortIndex
        {
            get => _sortIndex;
            protected set => _sortIndex = value;
        }

        public string Title
        {
            get => _title;
            protected set => _title = value;
        }

        private KTabControl _tabControl;
        public KTabControl TabControl => _tabControl
            ? _tabControl
            : _tabControl = GetComponent<KTabControl>();

        internal abstract void Setup(KTabController tabController);
        internal abstract void Uninstall();

        internal virtual void OnTabEnter()
        {
        }

        internal virtual void OnTabExit()
        {
        }
    }
}