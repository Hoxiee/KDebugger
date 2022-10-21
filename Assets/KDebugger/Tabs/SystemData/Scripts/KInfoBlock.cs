using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;

namespace KDebugger.Tabs.SystemData
{
    [DisallowMultipleComponent]
    public sealed class KInfoBlock : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _infoText;

        private float _refreshTime;

        public int SortIndex { get; private set; }
        public IList<KInfoEntry> Info { get; private set; } = new List<KInfoEntry>();
        
        public float RefreshTime
        {
            get => _refreshTime;
            set
            {
                CancelInvoke(nameof(Refresh));
                
                if (value <= 0)
                {
                    _refreshTime = value == 0 ? 0 : -1;
                }
                else
                {
                    _refreshTime = value;
                    InvokeRepeating(nameof(Refresh), 0, _refreshTime);
                }
            }
        }

        private void OnEnable()
        {
            if (RefreshTime <= 0) return;
            
            CancelInvoke(nameof(Refresh));
            InvokeRepeating(nameof(Refresh), 0, RefreshTime);
        }

        private void OnDisable()
        {
            if (RefreshTime <= 0) return;
            
            CancelInvoke(nameof(Refresh));
        }

        private void Update()
        {
            if (RefreshTime == 0) Refresh();
        }

        public void Setup(string title, IList<KInfoEntry> entries, int sortOrder = -1, float refreshTime = -1)
        {
            SortIndex = sortOrder;
            RefreshTime = refreshTime;
            
            _titleText.SetText(title);

            if (entries == null) return;
            
            Info = entries;
                
            Refresh();
        }
        
        public void Refresh()
        {
            if (Info == null || !_infoText) return;
            
            var sb = new StringBuilder();

            var maxTitleLength = Info
                    .Where(info => !string.IsNullOrEmpty(info.Title))
                    .Select(info => info.Title.Length)
                    .Prepend(0).Max();
            maxTitleLength += 2;

            for (var i = 0; i < Info.Count; i++)
            {
                var info = Info[i];
                var value = info.Value;

                if (i > 0) sb.AppendLine();

                if (!string.IsNullOrEmpty(info.Title))
                {
                    sb.Append($"<color={KTabSystemConst.InfoTitleColor}>{info.Title}:</color>");

                    for (var j = info.Title.Length; j < maxTitleLength; j++)
                    {
                        sb.Append(' ');
                    }
                }

                sb.Append($"<color={KTabSystemConst.InfoValueColor}>");
                sb.Append(value is bool b ? b ? "<sprite=1>" : "<sprite=0>" : value);
                sb.Append("</color>");
            }

            _infoText.SetText(sb);
        }
    }
}