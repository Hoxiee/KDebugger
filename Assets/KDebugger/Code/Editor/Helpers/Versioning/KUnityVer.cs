using System;
using System.Text;
using System.Text.RegularExpressions;

namespace KDebugger.Editor.Helpers
{
    public class KUnityVer : IComparable<KUnityVer>
    {
        public const string REGEX_PATTERN =
            @"^(?<major>(20(1([89])|2([0-3])))|6000|([6-9]\d{3}))(?>\.(?<minor>\d{1,2}))(?>\.(?<patch>\d{1,3}))?(?(patch)(?<release>[bf])(?<build>\d{1,3}))?$";
        
        public static readonly Regex Regex = new Regex(REGEX_PATTERN, RegexOptions.Compiled);
        
        public int Major { get; }
        public int Minor { get; }
        public int Patch { get; }
        public string Release { get; }
        public int Build { get; }
        
        public string Core => $"{Major.ToString()}.{Minor.ToString()}.{Patch.ToString()}";
        
        public KUnityVer(uint major, uint minor, uint patch, string release = null, uint build = 0)
        {
            Major = (int)major;
            Minor = (int)minor;
            Patch = (int)patch;
            Release = release;
            Build = (int)build;
        }
        
        public int CompareTo(KUnityVer other)
        {
            if (ReferenceEquals(this, other)) return 0;
            if (ReferenceEquals(null, other)) return 1;
            var majorComparison = Major.CompareTo(other.Major);
            if (majorComparison != 0) return majorComparison;
            var minorComparison = Minor.CompareTo(other.Minor);
            if (minorComparison != 0) return minorComparison;
            var patchComparison = Patch.CompareTo(other.Patch);
            if (patchComparison != 0) return patchComparison;
            var releaseComparison = string.Compare(Release, other.Release, StringComparison.Ordinal);
            if (releaseComparison != 0) return releaseComparison;
            return Build.CompareTo(other.Build);
        }

        public static bool operator <(KUnityVer v1, KUnityVer v2) => v1.CompareTo(v2) < 0;
        public static bool operator <=(KUnityVer v1, KUnityVer v2) => v1.CompareTo(v2) <= 0;
        public static bool operator >(KUnityVer v1, KUnityVer v2) => v1.CompareTo(v2) > 0;
        public static bool operator >=(KUnityVer v1, KUnityVer v2) => v1.CompareTo(v2) >= 0;
        public static bool operator ==(KUnityVer v1, KUnityVer v2) => Equals(v1, v2);
        public static bool operator !=(KUnityVer v1, KUnityVer v2) => !Equals(v1, v2);

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;

            return Equals((KUnityVer)obj);
        }

        public bool Equals(KUnityVer other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            return Major == other.Major && 
                   Minor == other.Minor && 
                   Patch == other.Patch && 
                   string.Equals(Release, other.Release) && 
                   Build == other.Build;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Major, Minor, Patch, Release, Build);
        }
        
        public override string ToString()
        {
            var sb = new StringBuilder()
                .Append(Major.ToString())
                .Append(".")
                .Append(Minor.ToString())
                .Append(".")
                .Append(Patch.ToString());
            
            if (string.IsNullOrEmpty(Release)) return sb.ToString();
            
            sb.Append(Release);
            sb.Append(Build);
            
            return sb.ToString();
        }
        
        public static implicit operator string(KUnityVer s)
        {
            return s.ToString();
        }

        public static implicit operator KUnityVer(string s)
        {
            return Parse(s);
        }

        public static bool IsValid(string version)
        {
            return Regex.IsMatch(version);
        }
        
        public static KUnityVer Parse(string version)
        {
            if (string.IsNullOrWhiteSpace(version)) return null;
            
            var match = Regex.Match(version);
            
            if (match.Groups.Count == 0) return null;
            
            var majorMatch = match.Groups["major"];
            var minorMatch = match.Groups["minor"];
            var patchMatch = match.Groups["patch"];
            var releaseMatch = match.Groups["release"];
            var buildMatch = match.Groups["build"];
            
            var major = majorMatch.Success ? uint.Parse(majorMatch.Value) : 0u;
            var minor = minorMatch.Success ? uint.Parse(minorMatch.Value) : 0u;
            var patch = patchMatch.Success ? uint.Parse(patchMatch.Value) : 0u;
            var release = releaseMatch.Success ? releaseMatch.Value : null;
            var build = release != null && buildMatch.Success ? uint.Parse(buildMatch.Value) : 0u;
            
            return new KUnityVer(major, minor, patch, release, build);
        }
    }
}