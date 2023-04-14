using System;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.EventBus;
using KDebugger.Services.Panel;
using KDebugger.Services.Settings;
using KDebugger.Services.TabSystem;
using KDebugger.Setup;
using KDebugger.Utilities;
using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace KDebugger.Core
{
    public static class KDebug
    {
        public static bool Initialized { get; private set; }
        public static DebugServices Services { get; private set; }
        public static TabContainer Tabs { get; private set; }
        
        private static KBootSettings _bootSettings;
        private static DebugPanel _debugPanel;
        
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
            _bootSettings = KBootSettings.GetInstance();
        }
        
        public static void Init()
        {
            if (Initialized) return;
            
            Services = new DebugServices();
            
            var container = new GameObject("[KDEBUGGER]");
            container.AddComponent<DebugBehaviourUpdater>();
            container.AddComponent<SetupLayer>();
            
            Object.DontDestroyOnLoad(container);
            
            _container = container.transform;
            
            Initialized = true;
            
            PostInit();
        }
        
        private static void PostInit()
        {
            RegisterServices();
            
            EnsureEventSystem();
            EnsureExamples();
        }
        
        public static void Dispose()
        {
            if (!Initialized) return;

            Object.Destroy(_container.gameObject);
            
            _container = null;
            _bootSettings = null;
            
            Initialized = false;
        }
        
        public static DebugTab Tab<T>() where T : DebugTab
        {
            return Tab(typeof(T));
        }
        
        public static DebugTab Tab(Type type)
        {
            if (!type.IsSubclassOf(typeof(DebugTab))) return null;

            // var tab = _debugPanel.TabController;
            
            return null;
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
            Register_EventBus();
            Register_Commands();
            Register_DebugPanel();
        }
        
        private static void Register_Settings()
        {
            Services.RegisterInstance(_bootSettings);
            Services.RegisterInstance(_bootSettings.CurrentSettings);
        }
        
        private static void Register_EventBus()
        {
            Services.Register<IEventBus, EventBus>();
        }
        
        private static void Register_DebugPanel()
        {
            Services.RegisterPrefab(_bootSettings.DebugPanelPrefab, _container, "Debug Panel");

            _debugPanel = Services.Resolve<DebugPanel>();
        }
        
        private static void Register_Commands()
        {
            Services.RegisterInstance(_bootSettings.Commands);
        }
        
        public sealed class TabContainer
        {
            
        }
    }
}
