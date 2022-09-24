using UnityEngine;

namespace Kato.KDebugger.Runtime.DebugPanel.TabSystem
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class KTab : MonoBehaviour
    {
        [field: SerializeField] public string Id { get; private set; }
        [field: Space]
        [field: SerializeField] public int SortIndex { get; private set; } = 0;
        [field: Space]
        [field: SerializeField] public string Title { get; private set; } = string.Empty;
        [field: SerializeField] public Sprite Icon { get; private set; } = null;

        public KTabButton AttachedButton { get; private set; }
        public KTabControl TabControl { get; private set; }

        private void Awake()
        {
            TabControl = GetComponent<KTabControl>();
        }

        public T GetTabControl<T>() where T : KTabControl
        {
            return (T) TabControl;
        }

        public void Setup(KTabButton button)
        {
            Id = Id.ToLower();
            Title = Title.ToUpper();
            
            gameObject.SetActive(false);
            
            AttachedButton = button;
        }
    }
}
