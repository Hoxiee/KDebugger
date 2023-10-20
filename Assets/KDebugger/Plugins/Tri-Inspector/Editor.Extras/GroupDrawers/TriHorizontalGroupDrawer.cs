using KDebugger.Plugins.TriInspector.Elements;
using KDebugger.Plugins.TriInspector;
using KDebugger.Plugins.TriInspector.GroupDrawers;
using UnityEngine;

[assembly: RegisterTriGroupDrawer(typeof(TriHorizontalGroupDrawer))]

namespace KDebugger.Plugins.TriInspector.GroupDrawers
{
    public class TriHorizontalGroupDrawer : TriGroupDrawer<DeclareHorizontalGroupAttribute>
    {
        public override TriPropertyCollectionBaseElement CreateElement(DeclareHorizontalGroupAttribute attribute)
        {
            return new TriHorizontalGroupElement(attribute.Sizes);
        }
    }
}