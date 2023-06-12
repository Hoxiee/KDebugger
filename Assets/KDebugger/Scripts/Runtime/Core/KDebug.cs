using System;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.DebugCamera;
using KDebugger.Services.Panel;
using KDebugger.Services.Settings;
using KDebugger.Services.Statistics;
using KDebugger.Services.Styling;
using KDebugger.Setup;
using KDebugger.Utilities;
using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace KDebugger.Core
{
    [DefaultExecutionOrder(-31999)]
    public static class KDebug
    {
        public static bool Initialized { get; private set; }
        
        public static DebugServices Services { get; private set; }
        
        private static KBootSettings _bootSettings;
        
        private static Transform _container;
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoInit()
        {
            if (_bootSettings.AutoInitialize)
            {
                Init();
            }
        }
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void PreInit()
        {
            KBootSettings.TryGetInstance(out _bootSettings);
        }
        
        /// <summary>
        /// Used to initialize all objects and services necessary for KDebugger to work.
        /// </summary>
        public static void Init()
        {
            if (Initialized) return;
            
            if (!_bootSettings)
            {
                if (!KBootSettings.TryGetInstance(out _bootSettings))
                {
                    Debug.LogError($"[KDEBUGGER] Error when initialization! <color=yellow>BootSettings</color> not found.\n" +
                                   $"<color=yellow>BootSettings</color> cannot be found in the path: \"{KBootSettings.RESOURCES_PATH}\"");
                    
                    return;
                }
            }
            
            var container = new GameObject("[KDEBUGGER]");
            container.AddComponent<DebugBehaviourUpdater>();
            
            Object.DontDestroyOnLoad(container);
            
            _container = container.transform;
            
            Services = new DebugServices();
            
            Initialized = true;
            
            PostInit();
            
            GC.Collect();
        }
        
        private static void PostInit()
        {
            RegisterServices();
            
            SetupLayer();
            
            EnsureEventSystem();
            EnsureExamples();
        }
        
        public static void Dispose()
        {
            if (!Initialized) return;
            
            Object.Destroy(_container.gameObject);

            _container = null;
            _bootSettings = null;

            Services = null;
            
            Initialized = false;
            
            GC.Collect();
        }

        public static bool CheckAndLogIfNotInitialized()
        {
            if (!Initialized)
            {
                Debug.LogError("[KDEBUGGER] KDebug is not initialized. You can manually initialize KDebug using the KDebug.Init()");
            }
            
            return !Initialized;
        }

        private static void SetupLayer()
        {
            _container.gameObject.AddComponent<SetupLayer>().SetupForAllChildren = true;
        }
        
        private static void EnsureEventSystem()
        {
            if (!_bootSettings.CurrentSettings.UI.AutoGenEventSystem) return;

            KDebuggerUtility.EnsureEventSystem();

            SceneManager.sceneLoaded += (scene, mode) => KDebuggerUtility.EnsureEventSystem();
        }
        
        private static void EnsureExamples()
        {
            if (!_bootSettings.CurrentSettings.EnableExamples) return;
            
            var examplesContainer = new GameObject("Examples");
            examplesContainer.transform.SetParent(_container);
            
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (var type in assembly.GetTypes())
                {
                    if (type.IsAbstract || !type.IsClass || !type.IsSubclassOf(typeof(KExample))) continue;
                    
                    var example = (KExample)examplesContainer.AddComponent(type);
                    
                    try
                    {
                        example.Init();
                    }
                    catch (Exception e)
                    {
                        Object.Destroy(example);

                        Debug.LogException(e);
                    }
                }
            }
        }
        
        private static void RegisterServices()
        {
            Register_Settings();
            
            Register_Logger();
            Register_EventBus();
            Register_Commands();
            Register_ThemeDatabase();
            Register_DebugCamera();
            Register_DebugStatistic();
            
            Register_DebugPanel();
        }
        
        private static void Register_Settings()
        {
            Services.RegisterInstance(_bootSettings);
            Services.RegisterInstance(_bootSettings.CurrentSettings);
        }
        
        private static void Register_Logger()
        {
            Services.RegisterInstance(_bootSettings.LoggerImpl);
        }
        
        private static void Register_EventBus()
        {
            Services.RegisterInstance(_bootSettings.EventBusImpl);
        }
        
        private static void Register_Commands()
        {
            Services.RegisterInstance(_bootSettings.Commands);
        }
        
        private static void Register_ThemeDatabase()
        {
            Services.RegisterInstance(_bootSettings.ThemeDatabase);

            var themeDatabase = Services.Resolve<ThemeDatabase>();

            themeDatabase.TrySetTheme(_bootSettings.CurrentSettings.UI.Theme);
        }
        
        private static void Register_DebugCamera()
        {
            if (_bootSettings.CurrentSettings.UI.Setup.Canvas.RenderMode == RenderMode.ScreenSpaceCamera && 
                _bootSettings.CurrentSettings.UI.Setup.Canvas.DebugCamera)
            {
                var camera = Object.Instantiate(_bootSettings.CurrentSettings.UI.Setup.Canvas.DebugCamera, _container);
                
                camera.name = "Debug Camera";
                camera.cullingMask = 1 << _bootSettings.CurrentSettings.UI.Setup.Layer;
                
                Services.RegisterInstance<IDebugCamera>(new DebugCamera(camera));
            }
            else
            {
                Services.RegisterInstance<IDebugCamera>(new DebugCamera(Camera.main));
            }
        }
        
        private static void Register_DebugStatistic()
        {
            var instance = new DebugStatistics();
            
            StatisticUpdater.Init(instance);
            
            Services.RegisterInstance(instance);
        }

        private static void Register_DebugPanel()
        {
            Services.RegisterPrefab<IDebugPanel, DebugPanel>(_bootSettings.DebugPanelPrefab, _container, "Debug Panel");
        }
    }
}
