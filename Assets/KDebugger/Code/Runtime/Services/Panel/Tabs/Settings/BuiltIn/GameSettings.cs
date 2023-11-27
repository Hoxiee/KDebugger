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
                            camera.gameObject.AddComponent<ShowWireframe>();

                            var wireframeCamera = Object.Instantiate(camera.gameObject);

                            wireframeCamera.AddComponent<ShowWireframe>();
                        }
                    }
                    else
                    {
                        if (camera != null)
                        {
                            if (camera.gameObject.TryGetComponent<ShowWireframe>(out var component))
                            {
                                Object.Destroy(component);
                            }
                        }
                    }

                    _showWireframes = value;
                });
#endif
            
            // TODO: Not fully implemented. It is not yet clear exactly how they need to be "switched".
            tabAPI.Parameters.AddDropdown(FEATURES_GROUP, "(WIP) Main Camera",
                getter: () =>
                {
                    var camera = Camera.main;
                    
                    return camera ? $"{camera.name} ({camera.GetInstanceID().ToString()})" : "None";
                },
                setter: value =>
                {
                    
                },
                values: () =>
                {
                    var cameraObjects = Camera.allCameras;
                    var cameras = new Dictionary<string, Camera>(Camera.allCamerasCount + 1) { { "None", null } };
                    
                    foreach (var cam in cameraObjects)
                    {
                        var camKey = $"{cam.name} ({cam.GetInstanceID().ToString()})";
                        
                        cameras[camKey] = cam;
                    }
                    
                    _cameras = cameras;
                    
                    return _cameras.Keys;
                }, true);
        }
    }
}