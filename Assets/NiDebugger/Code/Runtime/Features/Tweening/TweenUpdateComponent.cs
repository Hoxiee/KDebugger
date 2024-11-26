using UnityEngine;

namespace NiDebugger.Tweening
{
    [AddComponentMenu("")]
    public sealed class TweenUpdateComponent : MonoBehaviour
    {
        private static TweenUpdateComponent _instance;
        
        public static TweenUpdateComponent GetOrCreate()
        {
            if (_instance) return _instance;
            
            var go = new GameObject("Tween Update")
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            
            DontDestroyOnLoad(go);
            
            _instance = go.AddComponent<TweenUpdateComponent>();
            
            return _instance;
        }
    }
}