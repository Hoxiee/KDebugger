namespace KDebugger.Workflow
{
    public interface IEditorTick
    {
#if UNITY_EDITOR
        public void OnEditorTick();
#endif
    }
}