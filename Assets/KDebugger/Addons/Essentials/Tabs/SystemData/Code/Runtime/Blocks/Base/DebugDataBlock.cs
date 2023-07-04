using System;
using KDebugger.Extensions;
using KDebugger.Plugins.TriInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KDebugger.Tabs.SystemData.Blocks.Base
{
    public abstract class DebugDataBlock : DebugBlock
    {
    }
    
    [DeclareFoldoutGroup("Config")]
    [DeclareFoldoutGroup("Components")]
    public abstract class DebugDataBlockWithPin : DebugDataBlock, ISelectHandler, IPointerClickHandler, ISubmitHandler
    {
        public BlockStatus Status { get; private set; }
        
        [Group("Components")]
        [SerializeField] private Selectable _selectable;
        
        [Group("Components")]
        [SerializeField] private Toggle _toggle;

        private float _refreshTime;
        
        private void Update()
        {
            
        }

        public virtual void OnSelect(BaseEventData eventData)
        {
            
        }
        
        public virtual void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.IsMouseClick(0, 2) || eventData.IsTouch(1))
            {
               Toggle();
            }
        }
        
        public virtual void OnSubmit(BaseEventData eventData)
        {
            Toggle();
        }

        public void SetStatus(BlockStatus status)
        {
            switch (status)
            {
                case BlockStatus.Default:
                    SetStatusToDefault();
                    break;
                case BlockStatus.Pinned:
                    SetStatusToPinned();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(status), status, null);
            }

            Status = status;
        }

        private void SetStatusToDefault()
        {
            _selectable.enabled = true;
            _toggle.enabled = true;
        }
        
        private void SetStatusToPinned()
        {
            _selectable.enabled = false;
            _toggle.enabled = false;
        }
        
        private void Toggle()
        {
            _toggle.isOn = !_toggle.isOn;
            
            _selectable.Reselect();
        }
        
        public abstract void Refresh();
        
        public enum BlockStatus
        {
            Default,
            Pinned,
        }
    }
}