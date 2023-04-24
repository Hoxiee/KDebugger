using System;
using KDebugger.Plugins.TriInspector;
using UnityEngine;

namespace KDebugger.Core.Styling.Binding
{
    [Serializable]
    public sealed class PrefabBinder : BinderBase
    {
        [AssetsOnly]
        [SerializeField] private GameObject _prefab;
        
        public override Type ComponentType => null;
        
        protected override void OnInit()
        {
            
        }
        
        protected override void OnDispose()
        {
            
        }
        
        protected override void OnBind()
        {
            
        }
    }
}