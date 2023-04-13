using KDebugger.Plugins.TriInspector;
using KDebugger.Plugins.TriInspector.Elements;
using KDebugger.Plugins.TriInspector.GroupDrawers;

[assembly: RegisterTriGroupDrawer(typeof(TriTabGroupDrawer))]

namespace KDebugger.Plugins.TriInspector.GroupDrawers
{
    public class TriTabGroupDrawer : TriGroupDrawer<DeclareTabGroupAttribute>
    {
        public override TriPropertyCollectionBaseElement CreateElement(DeclareTabGroupAttribute attribute)
        {
            return new TriTabGroupElement();
        }
    }
}