using KDebugger.Plugins.TriInspector.Attributes;
using KDebugger.Plugins.TriInspector.Editor;
using KDebugger.Plugins.TriInspector.Editor.Elements;
using KDebugger.Plugins.TriInspector.Editor.GroupDrawers;

[assembly: RegisterTriGroupDrawer(typeof(TriVerticalGroupDrawer))]

namespace KDebugger.Plugins.TriInspector.Editor.GroupDrawers
{
    public class TriVerticalGroupDrawer : TriGroupDrawer<DeclareVerticalGroupAttribute>
    {
        public override TriPropertyCollectionBaseElement CreateElement(DeclareVerticalGroupAttribute attribute)
        {
            return new TriVerticalGroupElement();
        }
    }
}