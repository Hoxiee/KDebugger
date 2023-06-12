using KDebugger.Plugins.TriInspector;
using KDebugger.Plugins.TriInspector.Elements;
using KDebugger.Plugins.TriInspector.GroupDrawers;

[assembly: RegisterTriGroupDrawer(typeof(TriVerticalGroupDrawer))]

namespace KDebugger.Plugins.TriInspector.GroupDrawers
{
    public class TriVerticalGroupDrawer : TriGroupDrawer<DeclareVerticalGroupAttribute>
    {
        public override TriPropertyCollectionBaseElement CreateElement(DeclareVerticalGroupAttribute attribute)
        {
            return new TriVerticalGroupElement();
        }
    }
}