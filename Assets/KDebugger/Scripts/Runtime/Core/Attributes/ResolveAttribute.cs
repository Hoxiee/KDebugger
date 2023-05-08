using System;

namespace KDebugger.Core
{
    [AttributeUsage(AttributeTargets.Field)]
    public class ResolveAttribute : Attribute
    {
        public ResolveAttribute()
        {
            Cache = false;
        }
        
        public ResolveAttribute(bool cache)
        {
            Cache = cache;
        }
        
        public bool Cache { get; }
    }
}