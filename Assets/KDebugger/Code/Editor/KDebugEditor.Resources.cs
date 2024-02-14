namespace KDebugger.Editor
{
    public static partial class KDebugEditor
    {
        public static class Resources
        {
            private const string DISABLED_RESOURCE_PREFIX = "_disabled~";
            
            private static readonly string[] _defaultResourcesToDisable = new string[]
            {
                "internal:Art",
                "internal:Demo",
                "internal:Prefabs",
                
#if !KDEBUGGER_PLUGINS_ENABLED
                "internal:Plugins",
#endif
                
                KDebugEditorData.Refs.UserModulesFolder.Path,
                KDebugEditorData.Refs.UserRootFolder.Path,
                KDebugEditorData.Refs.UserUserFolder.Path,
                
                "all:KDebuggerContent",
            };
            
            public static bool SetEnableResources(bool enable)
            {
                
                
                return true;
            }
        }
    }
}