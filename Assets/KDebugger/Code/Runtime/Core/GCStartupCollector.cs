using System;
using UnityEngine;

namespace KDebugger.Core
{
    public sealed class GCStartupCollector : MonoBehaviour
    {
        private void Start()
        {
            GC.Collect();
            
            Destroy(gameObject);
        }
    }
}