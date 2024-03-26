using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Panel.Tabs
{
    public sealed class TabButtonCustomContent : DebugBehaviour
    {
        [SerializeField] private RectTransform _content;

        public void AddContent(RectTransform content)
        {
            Instantiate(content, _content);
        }
    }
}