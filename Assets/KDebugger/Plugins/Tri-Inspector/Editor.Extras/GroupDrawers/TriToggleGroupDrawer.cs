using KDebugger.Plugins.TriInspector.Elements;
using KDebugger.Plugins.TriInspector;
using KDebugger.Plugins.TriInspector.GroupDrawers;

[assembly: RegisterTriGroupDrawer(typeof(TriToggleGroupDrawer))]

namespace KDebugger.Plugins.TriInspector.GroupDrawers
{
    public class TriToggleGroupDrawer : TriGroupDrawer<DeclareToggleGroupAttribute>
    {
        public override TriPropertyCollectionBaseElement CreateElement(DeclareToggleGroupAttribute attribute)
        {
            return new TriBoxGroupElement(new TriBoxGroupElement.Props
            {
                title = attribute.Title,
                titleMode = TriBoxGroupElement.TitleMode.Toggle,
                expandedByDefault = attribute.Collapsible,
                hideIfChildrenInvisible = true,
            });
        }
    }
}