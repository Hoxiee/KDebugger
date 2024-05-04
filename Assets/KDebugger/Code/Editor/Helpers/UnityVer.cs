using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace KDebugger.Editor.Helpers
{
    public class UnityVer : IComparable<UnityVer>
    {
        public const string REGEX_PATTERN =
            @"^(?<major>[1-9]\d{0,3})(?>\.(?<minor>\d{1,3}))?(?>\.(?<patch>\d{1,3}))?(?(patch)(?<release>[bf]?)(?<build>\d{1,3}))?$";

        public static Regex Regex = new Regex(REGEX_PATTERN, RegexOptions.Compiled);
        
        public int Major { get; }
        public int Minor { get; }
        public int Patch { get; }
        public string Release { get; }
        public int Build { get; }

        public UnityVer(uint major, uint minor, uint patch, string release, uint build)
        {
            Major = (int)major;
            Minor = (int)minor;
            Patch = (int)patch;
            Release = release;
            Build = (int)build;
        }
        
        public int CompareTo(UnityVer other)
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

        public static bool operator <(UnityVer v1, UnityVer v2) => v1.CompareTo(v2) < 0;
        public static bool operator <=(UnityVer v1, UnityVer v2) => v1.CompareTo(v2) <= 0;
        public static bool operator >(UnityVer v1, UnityVer v2) => v1.CompareTo(v2) > 0;
        public static bool operator >=(UnityVer v1, UnityVer v2) => v1.CompareTo(v2) >= 0;
        public static bool operator ==(UnityVer v1, UnityVer v2) => Equals(v1, v2);
        public static bool operator !=(UnityVer v1, UnityVer v2) => !Equals(v1, v2);

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;

            return Equals((UnityVer)obj);
        }

        public bool Equals(UnityVer other)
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
            unchecked
            {
                var hashCode = Major;
                
                hashCode = (hashCode * 397) ^ Minor;
                hashCode = (hashCode * 397) ^ Patch;
                hashCode = (hashCode * 397) ^ (Release != null ? Release.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ Build;
                
                return hashCode;
            }
        }

        public override string ToString()
        {
            if (Major == 0)
            {
                return "Invalid version";
            }
            
            if (string.IsNullOrEmpty(Release))
            {
                return $"{Major.ToString()}.{Minor.ToString()}.{Patch.ToString()}";
            }
            
            return $"{Major.ToString()}.{Minor.ToString()}.{Patch.ToString()}{Release}{Build.ToString()}";
        }
        
        public static implicit operator string(UnityVer s)
        {
            return s.ToString();
        }

        public static implicit operator UnityVer(string s)
        {
            return Parse(s);
        }
        
        public static UnityVer Parse(string version)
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
            var build = buildMatch.Success ? uint.Parse(buildMatch.Value) : 0u;
            
            return new UnityVer(major, minor, patch, release, build);
        }
    }
}