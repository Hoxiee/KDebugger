using System.Text.RegularExpressions;

namespace NiDebugger.Editor
{
    internal static class RegexPatterns
    {
        public const string CAMEL_CASE_SPLITTER = @"(?<!^)(?=[A-Z][a-z])|(?<=[a-z])(?=[A-Z])";
        public const string PACKAGE = @"^[a-z][a-z0-9_]*(?:\.[a-z0-9_]+)*$";
        public const string DEFINE = @"^[A-Z][A-Z0-9_]*$";
        public const string URL = @"((([A-Za-z]{3,9}:(?:\/\/)?)(?:[-;:&=\+\$,\w]+@)?[A-Za-z0-9.-]+|(?:www.|[-;:&=\+\$,\w]+@)[A-Za-z0-9.-]+)((?:\/[\+~%\/.\w-_]*)?\??(?:[-\+=&;%@.\w_]*)#?(?:[.\!\/\\w]*))?)";
        public const string MARKDOWN_LINK = @"(?:(?:\[(?<text>.*)\])(?:\((?<url>https?\:\/\/.*?)(?:\s\)|\)))|(?<text>(?<url>https?\:\/\/\S*)))";
        public const string SEM_VER = SemVer.REGEX_PATTERN;
        public const string UNITY_VER = UnityVer.REGEX_PATTERN;
    }
    
    internal static class RegexExpressions
    {
        public static readonly Regex CamelCaseSplitter = new(RegexPatterns.CAMEL_CASE_SPLITTER, RegexOptions.Compiled);
        public static readonly Regex Package = new(RegexPatterns.PACKAGE, RegexOptions.Compiled);
        public static readonly Regex Define = new(RegexPatterns.DEFINE, RegexOptions.Compiled);
        public static readonly Regex Url = new(RegexPatterns.URL, RegexOptions.Compiled);
        public static readonly Regex MarkdownLink = new(RegexPatterns.MARKDOWN_LINK, RegexOptions.Compiled);
        public static readonly Regex SemVer = new(RegexPatterns.SEM_VER, RegexOptions.Compiled);
        public static readonly Regex UnityVer = new(RegexPatterns.UNITY_VER, RegexOptions.Compiled);
    }
}