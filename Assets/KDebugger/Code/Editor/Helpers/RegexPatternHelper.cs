using System.Text.RegularExpressions;

namespace KDebugger.Editor.Helpers.Utilities
{
    public static class RegexPatternHelper
    {
        public static class Patterns
        {
            public const string CAMEL_CASE_SPLITTER = @"(?<!^)(?=[A-Z][a-z])|(?<=[a-z])(?=[A-Z])";
            public const string PACKAGE = @"^[a-z][a-z0-9_]*(?:\.[a-z0-9_]+)*$";
            public const string DEFINE = @"^[A-Z][A-Z0-9_]*$";
            public const string URL = @"((([A-Za-z]{3,9}:(?:\/\/)?)(?:[-;:&=\+\$,\w]+@)?[A-Za-z0-9.-]+|(?:www.|[-;:&=\+\$,\w]+@)[A-Za-z0-9.-]+)((?:\/[\+~%\/.\w-_]*)?\??(?:[-\+=&;%@.\w_]*)#?(?:[.\!\/\\w]*))?)";
            public const string MARKDOWN_LINK = @"(?:(?:\[(?<text>.*)\])(?:\((?<url>https?\:\/\/.*?)(?:\s\)|\)))|(?<text>(?<url>https?\:\/\/\S*)))";
            public const string SEM_VER = KSemVer.REGEX_PATTERN;
            public const string UNITY_VER = KUnityVer.REGEX_PATTERN;
        }
        
        public static class Expressions
        {
            public static readonly Regex CamelCaseSplitter = new Regex(Patterns.CAMEL_CASE_SPLITTER, RegexOptions.Compiled);
            public static readonly Regex Package = new Regex(Patterns.PACKAGE, RegexOptions.Compiled);
            public static readonly Regex Define = new Regex(Patterns.DEFINE, RegexOptions.Compiled);
            public static readonly Regex Url = new Regex(Patterns.URL, RegexOptions.Compiled);
            public static readonly Regex MarkdownLink = new Regex(Patterns.MARKDOWN_LINK, RegexOptions.Compiled);
            public static readonly Regex SemVer = new Regex(Patterns.SEM_VER, RegexOptions.Compiled);
            public static readonly Regex UnityVer = new Regex(Patterns.UNITY_VER, RegexOptions.Compiled);
        }
    }
}