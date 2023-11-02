using UnityEngine;

namespace KDebugger.Core.Components
{
    public sealed class ShowWireframe : MonoBehaviour
    {
        private void OnPreRender()
        {
            GL.wireframe = true;
        }
        
        private void OnPostRender()
        {
            GL.wireframe = false;
        }
    }
}