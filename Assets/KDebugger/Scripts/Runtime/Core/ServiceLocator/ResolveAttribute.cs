using System;

namespace KDebugger.Core.ServiceLocator
{
    [AttributeUsage(AttributeTargets.Field)]
    public class ResolveAttribute : Attribute
    {
        public bool Cache { get; }
        public GetFrom GetFromIfFailed { get; }
        
        public ResolveAttribute()
        {
            Cache = false;
            GetFromIfFailed = GetFrom.Self;
        }
        
        public ResolveAttribute(bool cache)
        {
            Cache = cache;
        }
        
        public ResolveAttribute(GetFrom getFromIfFailed)
        {
            GetFromIfFailed = getFromIfFailed;
        }
        
        public ResolveAttribute(bool cache, GetFrom getFromIfFailed)
        {
            Cache = cache;
            GetFromIfFailed = getFromIfFailed;
        }
    }
    
    public enum GetFrom
    {
        Self,
        Parent,
        Children,
    }
}