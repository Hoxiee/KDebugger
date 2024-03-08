namespace KDebugger
{
    public static class MenuPaths
    {
        public const string ROOT = "KDebugger/";
        public const string DEV = ROOT + "Dev/";
        public const string DEV_PROVIDERS = DEV + "Providers/";
        public const string INTERNAL = ROOT + "_Internal/";
        public const string INTERNAL_MODULES = INTERNAL + "Modules/";
        
        public const string UI = ROOT + "UI/";
        public const string SETUP = ROOT + "Setup/";
        public const string PANEL = ROOT + "Panel/";
        public const string STYLING = ROOT + "Styling/";

        public const int ITEM_ORDER_INTERNAL = 256;
        public const int ITEM_ORDER_INTERNAL_MODULES = 224;
        public const int ITEM_ORDER_DEV = 164;
        public const int ITEM_ORDER_SETTINGS = 128;
    }
}