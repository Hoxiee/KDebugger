namespace NiDebugger.Editor.Dev.DependencyUpdater
{
    internal static class DependencyUpdaterConstants
    {
        public static class Menu
        {
            public const string ROOT = Constants.Menu.DEBUGGER_DEV + "/";
            
            public const int ITEM_ORDER = Constants.Menu.Order.DEV;
        }
        
        public static class Window
        {
            public const string NAME = Constants.DEBUGGER_NAME + " Dependency Updater";
            public const string MENU_ITEM = Constants.Menu.DEBUGGER_DEV + "Dependency Updater Window";
        }
    }
}