using KDebugger.Plugins.TriInspector;
using KDebugger.Plugins.TriInspector.Elements;
using KDebugger.Plugins.TriInspector.GroupDrawers;

[assembly: RegisterTriGroupDrawer(typeof(TriBoxGroupDrawer))]

namespace KDebugger.Plugins.TriInspector.GroupDrawers
{
    public class TriBoxGroupDrawer : TriGroupDrawer<DeclareBoxGroupAttribute>
    {
        public override TriPropertyCollectionBaseElement CreateElement(DeclareBoxGroupAttribute attribute)
        {
            return new TriBoxGroupElement(new TriBoxGroupElement.Props
            {
                title = attribute.Title,
                titleMode = attribute.HideTitle
                    ? TriBoxGroupElement.TitleMode.Hidden
                    : TriBoxGroupElement.TitleMode.Normal,
                headerColorHex = attribute.HeaderColor,
                showIfEmpty = attribute.ShowIfEmpty,
                titleColorHex = attribute.TitleColor,
            });
        }
    }
}