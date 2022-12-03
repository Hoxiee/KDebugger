using KDebugger.Tabs.Commands.View.Commands.Context;
using TMPro;
using UnityEngine;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd.Base
{
    [DisallowMultipleComponent]
    public abstract class KCmd : MonoBehaviour
    {
        [Header("Cmd")]
        [SerializeField] private TextMeshProUGUI _title;

        public KCmdEntry CmdEntry { get; private set; }

        public TextMeshProUGUI Title => _title;

        private KCmdContext _contextPrefab;
        private KCmdContext ContextPrefab => _contextPrefab 
            ? _contextPrefab 
            : _contextPrefab = Resources.Load<KCmdContext>(KTabCommandsConst.CmdContextPath);

        private KCmdContext _context;
        protected KCmdContext Context => _context
            ? _context
            : (_context = GetComponentInChildren<KCmdContext>()) != null
                ? _context
                : _context = Instantiate(ContextPrefab, transform);

        protected virtual void Awake()
        {
        }

        protected virtual void Start()
        {
        }

        protected virtual void OnEnable()
        {
        }

        protected virtual void OnDisable()
        {
        }

        public void SetCmdEntry(KCmdEntry cmdEntry)
        {
            if (CmdEntry.Equals(default)) return;

            CmdEntry = cmdEntry;
        }

        protected virtual void Refresh()
        {
        }
    }
}