using KDebugger.Core.ServiceLocator;
using UnityEngine;

namespace KDebugger.Services.DebugCamera
{
    public interface IDebugCamera : IDebugService
    {
        public Camera Camera { get; }
    }
}