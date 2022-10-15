using UnityEngine;

namespace KDebugger
{
    public abstract class KExample : MonoBehaviour
    {
        public abstract void Initialize();

        protected virtual void OnDestroy()
        {
        }
    }
}