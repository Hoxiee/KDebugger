using System;
using UnityEngine;

namespace NiDebugger
{
    [Serializable]
    internal struct ServiceImpl
    {
        [SerializeField] private string _type;
        [SerializeField] private string _service;
        
        public Type Type => Type.GetType(_type);
        public Type ServiceType => Type.GetType(_service);
    }
}