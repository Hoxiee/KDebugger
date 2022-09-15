using Kato.KDebugger.Tabs.Commands.Context;
using TMPro;
using UnityEngine;

namespace Kato.KDebugger.Tabs.Commands
{
    [DisallowMultipleComponent]
    public abstract class KCmd : MonoBehaviour
    {
        [field: Header("Cmd")]
        [field: SerializeField]
        protected TextMeshProUGUI Title { get; private set; }
        
        public KCmdEntry CmdEntry { get; private set; }

        private KCmdContext _context;
        private KCmdContext _contextPrefab;

        protected KCmdContext Context
        {
            get
            {
                if (_context) return _context;

                _context = GetComponentInChildren<KCmdContext>();

                if (_context) return _context;

                _contextPrefab ??= Resources.Load<KCmdContext>(KTabCommandsConst.CmdContextPath);
                _context = Instantiate(_contextPrefab);

                return _context;
            }
        }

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
            if (!CmdEntry.Equals(default)) return;

            CmdEntry = cmdEntry;
        }

        protected virtual void Refresh()
        {
        }
    }
}