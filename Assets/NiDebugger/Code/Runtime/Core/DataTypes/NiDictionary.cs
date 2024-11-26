using System;
using NiDebugger.Internal.SerializableDictionary;

namespace NiDebugger
{
    [Serializable]
    internal class NiDictionary<TKey, TValue> : UnityDictionary<TKey, TValue>
    {
    }
}