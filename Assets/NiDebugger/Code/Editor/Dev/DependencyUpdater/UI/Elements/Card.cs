namespace NiDebugger.Editor.Dev.DependencyUpdater
{
    public class Card : UnityEngine.UIElements.VisualElement
    {
        public Card(string title)
        {
            AddToClassList("card");
            
            var header = new UnityEngine.UIElements.Label(title);
            header.AddToClassList("card-header");
            Add(header);
        }
    }
}