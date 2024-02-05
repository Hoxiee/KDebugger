using System.Collections.Generic;
using KDebugger.Core.Components;
using UnityEngine;

namespace KDebugger.Services.Panel.Tabs.Settings.BuiltIn
{
    internal static class GameSettings
    {
        public const string FEATURES_GROUP = "Features";
        
        private static bool _showWireframes;
        private static Dictionary<string, Camera> _cameras = new Dictionary<string, Camera> { { "None", null } };
        
        public static void Install_Features(SettingsTab.TabAPI tabAPI)
        {
#if UNITY_STANDALONE
            tabAPI.Parameters.Add(FEATURES_GROUP, "Show Wireframes",
                getter: () => _showWireframes,
                setter: value =>
                {
                    var camera = Camera.main;

                    if (value)
                    {
                        if (camera != null)
                        {
                            var wireframeCamera = new GameObject($"{camera.name} (Wireframe)").AddComponent<Camera>();
                            wireframeCamera.CopyFrom(camera);
                            wireframeCamera.clearFlags = CameraClearFlags.Depth;
                            
                            wireframeCamera.transform.SetParent(camera.transform);
                            
                            wireframeCamera.gameObject.AddComponent<ShowWireframe>();
                        }
                    }
                    else
                    {
                        if (camera != null)
                        {
                            var child = camera.gameObject.GetComponentInChildren<ShowWireframe>(true);

                            if (child)
                            {
                                Object.Destroy(child.gameObject);
                            } 
                        }
                    }

                    _showWireframes = value;
                });
#endif
        }
    }
}