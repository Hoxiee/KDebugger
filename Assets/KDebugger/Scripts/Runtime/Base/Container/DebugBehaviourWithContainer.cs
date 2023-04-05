using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Base.Container
{
    public abstract class DebugBehaviourWithContainer : DebugBehaviour
    {
        [SerializeField] protected UIContainer Container;
        
        public void Visible()
        {
            ChangeVisibility(true);
        }
        
        public void Invisible()
        {
            ChangeVisibility(false);
        }
        
        public void ToggleVisibility()
        {
            ChangeVisibility(!gameObject.activeSelf);
        }
        
        public virtual void ChangeVisibility(bool visible)
        {
            gameObject.SetActive(visible);
        }
    }
}