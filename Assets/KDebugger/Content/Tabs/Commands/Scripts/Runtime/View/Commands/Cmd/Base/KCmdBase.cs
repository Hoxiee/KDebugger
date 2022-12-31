using KDebugger.Packages.KDebugger_Main.Tabs.Commands.Scripts.Runtime.View.Commands;
using KDebugger.Tabs.Commands.View.Commands.UI;
using TMPro;
using UnityEngine;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd.Base
{
    [DisallowMultipleComponent]
    public abstract class KCmdBase : MonoBehaviour
    {
        [Header("Cmd")]
        [SerializeField] private TextMeshProUGUI _title;

        public KCmdEntry CmdEntry { get; private set; }

        public TextMeshProUGUI Title => _title;

        private static KCmdContext _contextPrefab;
        private static KCmdContext ContextPrefab => _contextPrefab 
            ? _contextPrefab 
            : _contextPrefab = Resources.Load<KCmdContext>(KTabCommandsConst.CmdContextPath);

        private KCmdContext _context;
        protected KCmdContext Context => _context
            ? _context
            : (_context = GetComponentInChildren<KCmdContext>(true)) != null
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