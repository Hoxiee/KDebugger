using UnityEngine;

namespace NiDebugger.Tweening
{
    internal struct TweenHandle
    {
        public readonly MonoBehaviour Owner;
        public readonly Coroutine Routine;
        
        public TweenHandle(MonoBehaviour owner, Coroutine routine)
        {
            Owner = owner;
            Routine = routine;
        }
        
        public static readonly TweenHandle Invalid = new(null, null);
    }
}