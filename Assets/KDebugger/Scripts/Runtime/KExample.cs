namespace KDebugger
{
    public abstract class KExample : KMonoBehaviour
    {
        public abstract void Initialize();

        protected virtual void OnDestroy()
        {
        }
    }
}