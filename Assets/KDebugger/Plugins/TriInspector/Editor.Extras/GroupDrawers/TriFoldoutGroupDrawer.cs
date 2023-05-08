using KDebugger.Plugins.TriInspector;
using KDebugger.Plugins.TriInspector.Elements;
using KDebugger.Plugins.TriInspector.GroupDrawers;

[assembly: RegisterTriGroupDrawer(typeof(TriFoldoutGroupDrawer))]

namespace KDebugger.Plugins.TriInspector.GroupDrawers
{
    public class TriFoldoutGroupDrawer : TriGroupDrawer<DeclareFoldoutGroupAttribute>
    {
        public override TriPropertyCollectionBaseElement CreateElement(DeclareFoldoutGroupAttribute attribute)
        {
            return new TriBoxGroupElement(new TriBoxGroupElement.Props
            {
                title = attribute.Title,
                titleMode = TriBoxGroupElement.TitleMode.Foldout,
                expandedByDefault = attribute.Expanded,
                showIfEmpty = attribute.ShowIfEmpty,
                headerColorHex = attribute.HeaderColor,
                titleColorHex = attribute.TitleColor,
            });
        }
    }
}