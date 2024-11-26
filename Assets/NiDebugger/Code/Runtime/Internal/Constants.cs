using System.Diagnostics.CodeAnalysis;

namespace NiDebugger
{
    [SuppressMessage("ReSharper", "MemberHidesStaticFromOuterClass")]
    [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    [SuppressMessage("ReSharper", "UnusedType.Global")]
    internal static class Constants
    {
        public const string DEBUGGER_NAME = "NiDebugger";
        
        public static class Compiler
        {
            public const string DEFINE = "NI_DEBUGGER";
            public const string DEV_DEFINE = "NI_DEBUGGER_DEV";
        }

        public static class Assembly
        {
            public const string RUNTIME = DEBUGGER_NAME;
            public const string EDITOR = RUNTIME + ".Editor";
            
            public static class Unity
            {
                public const string RUNTIME = "Assembly-CSharp";
                public const string EDITOR = "Assembly-CSharp-Editor";
            }

            public static class Internal
            {
                public const string RUNTIME = DEBUGGER_NAME + ".Internal";
                public const string EDITOR = RUNTIME + ".Editor";
            }

            public static class Plugins
            {
                public const string RUNTIME = DEBUGGER_NAME + ".Plugins";
                public const string EDITOR = RUNTIME + ".Editor";
            }
        }

        public static class Naming
        {
            public const string ROOT_OBJECT = "[" + DEBUGGER_NAME + "]";
        }
        
        public static class Colors
        {
            public const string LOG = "yellow";
        }
        
        public static class Menu
        {
            public const string ROOT = "Tools/" + DEBUGGER_NAME + "/";
            
            public const string UI = ROOT + "UI/";
            public const string DIAGNOSTICS = ROOT + "Diagnostics/";
            
            public const string INTERNAL = ROOT + "_Internal/";
            public static class Internal
            {
                public const string TEMP = INTERNAL + "Temp/";
            }
            
            public const string DEV = ROOT + "Dev/";
            public static class Dev
            {
                public const string PROVIDERS = DEV + "Providers/";
            }

#if NI_DEBUGGER_DEV
            public const string DEBUGGER_DEV = ROOT + "Debugger Dev/";
            public static class DebuggerDev
            {
                public const string PROVIDERS = DEV + "Providers/";
            }
#endif
            
            public static class Order
            {
                public const int INTERNAL = 256;
                public const int INTERNAL_MODULES = 224;
                public const int DEV = 164;
                public const int SETTINGS = 128;
            }
        }
        
        public static class Resources
        {
            private const string INTERNAL_DIRECTORY = DEBUGGER_NAME + "/_Internal/";
            
            public const string BOOT_SETTINGS_NAME = DEBUGGER_NAME + " Boot Settings";
            public const string BOOT_SETTINGS_PATH = INTERNAL_DIRECTORY + BOOT_SETTINGS_NAME;
            
            public const string EDITOR_SETTINGS_NAME = DEBUGGER_NAME + " Editor Settings";
            public const string EDITOR_SETTINGS_PATH = INTERNAL_DIRECTORY + EDITOR_SETTINGS_NAME;
        }
    }
}