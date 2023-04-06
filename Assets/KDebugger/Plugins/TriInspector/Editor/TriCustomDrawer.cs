namespace KDebugger.Plugins.TriInspector.Editor
{
    public abstract class TriCustomDrawer : TriPropertyExtension
    {
        internal int Order { get; set; }

        public abstract TriElement CreateElementInternal(TriProperty property, TriElement next);
    }
}