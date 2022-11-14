using System.Collections.Generic;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using UnityEngine;

namespace KDebugger.Tabs.Commands.View.Commands
{
    [DisallowMultipleComponent]
    public sealed class KCommands : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private KCmdGroup _cmdGroupPrefab;

        [Header("Components")]
        [SerializeField] private RectTransform _cmdGroupContainer;

        private readonly Dictionary<string, KCmdGroup> _groups = new Dictionary<string, KCmdGroup>();

        public void ShowCmdGroup(string title)
        {
            title = title.ToLower();

            if (!_groups.ContainsKey(title)) return;

            _groups[title].gameObject.SetActive(true);
        }

        public void HideCmdGroup(string title)
        {
            title = title.ToLower();

            if (!_groups.ContainsKey(title)) return;

            _groups[title].gameObject.SetActive(false);
        }

        public bool AddCmdEntry(KCmdEntry entry)
        {
            var group = _groups.ContainsKey(entry.Group)
                ? _groups[entry.Group]
                : CreateCmdGroup(entry.Group);

            group.AddCmdEntry(entry);

            return true;
        }

        public bool RemoveCmdEntry(KCmdEntry entry)
        {
            return _groups.ContainsKey(entry.Group) && _groups[entry.Group].RemoveCmdEntry(entry);
        }

        public bool ReplaceCmdEntry(KCmdEntry oldEntry, KCmdEntry newEntry)
        {
            return RemoveCmdEntry(oldEntry) && AddCmdEntry(newEntry);
        }

        private KCmdGroup CreateCmdGroup(string title)
        {
            if (_groups.ContainsKey(title.ToLower())) return null;

            var group = Instantiate(_cmdGroupPrefab, _cmdGroupContainer, false);

            group.Setup(title);
            group.name = title.ToUpper();

            _groups.Add(title.ToLower(), group);

            return _groups[title.ToLower()];
        }
    }
}
