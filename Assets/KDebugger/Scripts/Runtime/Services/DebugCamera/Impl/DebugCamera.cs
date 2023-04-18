using UnityEngine;

namespace KDebugger.Services.DebugCamera
{
    public sealed class DebugCamera : IDebugCamera
    {
        public Camera Camera { get; }
        
        public DebugCamera(Camera camera)
        {
            Camera = camera;
        }
    }
}