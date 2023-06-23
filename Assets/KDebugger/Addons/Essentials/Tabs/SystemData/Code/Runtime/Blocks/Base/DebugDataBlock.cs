using UnityEngine;
using UnityEngine.EventSystems;

namespace KDebugger.Addons.Essentials.Tabs.SystemData.Blocks.Base
{
    public abstract class DebugDataBlock : DebugBlock
    {
    }
    
    public abstract class DebugDataBlockPin : DebugDataBlock
    {
    }
    
    public abstract class DebugDataBlockWithPin : DebugDataBlock, ISelectHandler, IPointerClickHandler, ISubmitHandler
    {
        [SerializeField] public DebugDataBlockPin _pin;

        public void OnSelect(BaseEventData eventData)
        {
            OnSelected(eventData);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            OnClicked(eventData);
        }

        public void OnSubmit(BaseEventData eventData)
        {
            OnSubmitted(eventData);
        }

        protected abstract void OnSelected(BaseEventData eventData);
        protected abstract void OnClicked(PointerEventData eventData);
        protected abstract void OnSubmitted(BaseEventData eventData);
    }
}