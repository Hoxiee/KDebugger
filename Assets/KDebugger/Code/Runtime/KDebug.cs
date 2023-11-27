using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using KDebugger;
using KDebugger.Core;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.DebugCamera;
using KDebugger.Services.Panel;
using KDebugger.Services.Settings;
using KDebugger.Services.Statistics;
using KDebugger.Services.Styling;
using KDebugger.Services.Tabs;
using KDebugger.Setup;
using KDebugger.Utilities;
using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// ReSharper disable once CheckNamespace
[PublicAPI]
[DefaultExecutionOrder(-31999)]
public static class KDebug
{
    public static bool Initialized { get; private set; }
    
    public static DebugServices Services { get; private set; }
    public static DebugTabsContainer Tabs { get; private set; }
    public static DebugToolsContainer Tools { get; private set; }
    
    private static KBootSettings _bootSettings;
    
    private static Transform _container;
    
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoInit()
    {
        if (_bootSettings.AutoInit)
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
                KDebug.LogError($"Error when initialization! <color=yellow>BootSettings</color> not found.\n" +
                               $"<color=yellow>BootSettings</color> cannot be found in the path: \"{KBootSettings.RESOURCES_PATH}\"");

                return;
            }
        }
        
        var container = new GameObject($"[{KDebugConst.DEBUGGER_NAME}]");
        container.AddComponent<DebugBehaviourUpdater>();
        
        Object.DontDestroyOnLoad(container);
        
        _container = container.transform;
        
        Services = new DebugServices();
        
        Initialized = true;
        
        Register_Settings();
        
        Register_Services();
        
        Register_DebugPanel();
        
        _container.gameObject.AddComponent<SetupLayer>().SetupForAllChildren = true;
        
        EnsureEventSystem();
        EnsureExamples();
        EnsureMonoTools();
        
        if (_bootSettings.CurrentSettings.CollectGarbageAfterStartup)
        {
            new GameObject("Startup GC.Collect()").AddComponent<GCStartupCollector>();
        }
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
    
    #region Public Methods

    /// <summary>
    /// Displays a message in the console with the added categories.
    /// </summary>
    /// <param name="message">Message to output.</param>
    /// <param name="categories">Categories to add before output.</param>
    public static void Log(string message, params string[] categories)
    {
        Log(LogType.Log, message, categories);
    }
    
    /// <summary>
    /// Displays a warning message in the console with the added categories.
    /// </summary>
    /// <param name="message">Message to output.</param>
    /// <param name="categories">Categories to add before output.</param>
    public static void LogWarning(string message, params string[] categories)
    {
        Log(LogType.Warning, message, categories);
    }
    
    /// <summary>
    /// Displays a error message in the console with the added categories.
    /// </summary>
    /// <param name="message">Message to output.</param>
    /// <param name="categories">Categories to add before output.</param>
    public static void LogError(string message, params string[] categories)
    {
        Log(LogType.Error, message, categories);
    }
    
    /// <summary>
    /// Check for KDebugger initialization, if not, it will return false
    /// </summary>
    /// <param name="logIfNot">Whether to output to text in the console if not initialized</param>
    /// <returns></returns>
    public static bool CheckInitialization(bool logIfNot = true)
    {
        if (!Initialized && logIfNot)
        {
            Debug.LogError("[KDEBUGGER] KDebug is not initialized. You can manually initialize KDebug using the KDebug.Init()");
        }

        return !Initialized;
    }
    
    #endregion
    
    #region Private Methods
    
    private static void Log(LogType logType, string message, params string[] categories)
    {
        var categoryString = $"[<color={KDebugConst.LOG_MESSAGE_CATEGORY_COLOR}>{KDebugConst.DEBUGGER_NAME}</color>]";
        
        foreach (var category in categories)
        {
            categoryString = string.Format("{0}[<color={1}>{2}</color>]", 
                categoryString, KDebugConst.LOG_MESSAGE_CATEGORY_COLOR, category);
        }
        
        var logText = string.Format("{0} {1}", categoryString, message);
        
        switch (logType)
        {
            case LogType.Log:
                Debug.Log(logText);
                break;
            case LogType.Warning:
                Debug.LogWarning(logText);
                break;
            case LogType.Error:
            case LogType.Assert:
            case LogType.Exception:
                Debug.LogError(logText);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(logType), logType, null);
        }
    }
    
    private static void EnsureEventSystem()
    {
        if (!_bootSettings.CurrentSettings.UI.AutoGenEventSystem) return;

        KDebuggerUtility.EnsureEventSystem();

        SceneManager.sceneLoaded += (scene, mode) => KDebuggerUtility.EnsureEventSystem();
    }

    private static void EnsureMonoTools()
    {
        var examplesContainer = new GameObject("Tools");
        examplesContainer.transform.SetParent(_container);
        
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (var type in assembly.GetTypes())
            {
                if (!type.IsAbstract && type.IsClass && !type.IsSubclassOf(typeof(Attribute)))
                {
                    if (Array.Exists(type.GetInterfaces(), t => t == typeof(IDebugTool)))
                    {
                        var attribute = (DebugToolResourceAttribute)type.GetCustomAttribute(typeof(DebugToolResourceAttribute));
                        
                        if (type.IsSubclassOf(typeof(DebugBehaviour)) && attribute != null)
                        {
                            Object.Instantiate(Resources.Load(attribute.Path), examplesContainer.transform);
                        }
                    }
                }
            }
        }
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

                examplesContainer.AddComponent(type);
            }
        }
    }

    #endregion
    
    #region Service Registration
    
    [MethodImpl(256)]
    private static void Register_Services()
    {
        Register_EventBus();
        Register_Commands();
        Register_ThemeDatabase();
        Register_VisualParameters();
        Register_DebugCamera();
        Register_DebugStatistics();
    }
    
    private static void Register_DebugPanel()
    {
        Services.RegisterPrefab<IDebugPanel, DebugPanel>(_bootSettings.DebugPanelPrefab, _container, "Debug Panel");
        
        var debugPanel = Services.Resolve<IDebugPanel>();
        
        Tabs = new DebugTabsContainer(debugPanel);
        Tools = new DebugToolsContainer(debugPanel);
    }

    [MethodImpl(256)]
    private static void Register_Settings()
    {
        Services.RegisterInstance(_bootSettings);
        Services.RegisterInstance(_bootSettings.CurrentSettings);
    }
    
    [MethodImpl(256)]
    private static void Register_EventBus()
    {
        Services.RegisterInstance(_bootSettings.EventBusImpl);
    }
    
    [MethodImpl(256)]
    private static void Register_Commands()
    {
        Services.RegisterInstance(_bootSettings.Commands);
    }

    [MethodImpl(256)]
    private static void Register_VisualParameters()
    {
        Services.RegisterInstance(_bootSettings.VisualParameters);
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
    
    private static void Register_DebugStatistics()
    {
        var instance = new GameObject("Debug Statistics").AddComponent<DebugStatistics>();
        instance.transform.SetParent(_container);
        
        Services.RegisterInstance<IDebugStatistics>(instance);
    }

    #endregion
    
    private sealed class GCStartupCollector : MonoBehaviour
    {
        private void Start()
        {
            GC.Collect();
            
            Destroy(gameObject);
        }
    }
}

// ReSharper disable once CheckNamespace
[PublicAPI]
public sealed partial class DebugTabsContainer
{
    private IDebugPanel DebugPanel { get; }
    private TabController Tabs { get; }

    public DebugTabsContainer(IDebugPanel debugPanel)
    {
        DebugPanel = debugPanel;
        Tabs = debugPanel.Tabs;
    }
}

// ReSharper disable once CheckNamespace
[PublicAPI]
public sealed partial class DebugToolsContainer
{
    private IDebugPanel DebugPanel { get; }

    public DebugToolsContainer(IDebugPanel debugPanel)
    {
        DebugPanel = debugPanel;
    }
}