using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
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
    
    private static Transform _container;
    
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoInit()
    {
        if (KBootSettings.InitMode != KBootSettings.InitializationMode.Automatic) return;
        
        Init();
    }
    
    /// <summary>
    /// Used to initialize all objects and services necessary for KDebugger to work.
    /// If auth is enabled, enter the correct accessCode for init.
    /// </summary>
    public static void Init(string accessCode = null)
    {
        if (Initialized) return;
        
        if (KBootSettings.EnableAuth)
        {
            InitAuthScreen(accessCode);
        }
        else
        {
            InitDebugger();
        }
    }
    
    [Obfuscation]
    private static void InitAuthScreen(string accessCode = null)
    {
        if (Initialized) return;
        
        InitBase();

        if (string.IsNullOrEmpty(accessCode))
        {
            Tabs = new DebugTabsContainer(null);
            Tools = new DebugToolsContainer(null);
            
            // TODO: Make auth screen
        }
        else
        {
            KBootSettings.TryAuth(accessCode);
        }
        
        KBootSettings.OnAuthSuccess += InitDebugger;
    }
    
    [Obfuscation]
    private static void InitDebugger()
    {
        InitBase();
        
        if (Tabs != null && Tools != null) return;
        
        Register_Services();
        Register_DebugPanel();
        
        _container.gameObject.AddComponent<SetupLayer>().SetupForAllChildren = true;

        if (KBootSettings.CurrentSettings.Project.HideInHierarchy)
        {
            _container.hideFlags = HideFlags.HideInHierarchy;
        }
        
        EnsureEventSystem();
        EnsureExamples();
        EnsureMonoTools();
        
        if (KBootSettings.CurrentSettings.Project.CollectGarbageAfterStartup)
        {
            new GameObject("Garbage Collector").AddComponent<GarbageCollector>();
        }
    }
    
    [Obfuscation]
    private static void InitBase()
    {
        if (Initialized) return;
        
        var container = new GameObject("[KDebugger]").AddComponent<DebugBehaviourUpdater>();
        
        Object.DontDestroyOnLoad(container);
        
        _container = container.transform;
        
        _container.hideFlags |= HideFlags.NotEditable;
        
        Services = new DebugServices();
        
        Register_Settings();
        
        Initialized = true;
    }

    public static void Dispose()
    {
        if (!Initialized) return;

        Object.Destroy(_container.gameObject);

        _container = null;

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
        if (KBootSettings.CurrentSettings.Project.LogLevel == KSettings.LogLevelMask.None) return;
        
        var categoryString = $"[<color=yellow>KDebugger</color>]";
        
        foreach (var category in categories)
        {
            categoryString = $"{categoryString}[<color=yellow>{category}</color>]";
        }
        
        var logText = $"{categoryString} {message}";
        
        switch (logType)
        {
            case LogType.Log:
                if ((KBootSettings.CurrentSettings.Project.LogLevel & KSettings.LogLevelMask.Log) == 0) return;
                Debug.Log(logText);
                break;
            case LogType.Warning:
                if ((KBootSettings.CurrentSettings.Project.LogLevel & KSettings.LogLevelMask.Warning) == 0) return;
                Debug.LogWarning(logText);
                break;
            case LogType.Error:
            case LogType.Assert:
            case LogType.Exception:
                if ((KBootSettings.CurrentSettings.Project.LogLevel & KSettings.LogLevelMask.Error) == 0) return;
                Debug.LogError(logText);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(logType), logType, null);
        }
    }
    
    private static void EnsureEventSystem()
    {
        if (!KBootSettings.CurrentSettings.UI.AutoGenEventSystem) return;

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
        if (!KBootSettings.CurrentSettings.Features.EnableExamples) return;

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
        Services.RegisterPrefab<IDebugPanel, DebugPanel>(KBootSettings.DebugPanelPrefab, _container, "Debug Panel");
        
        var debugPanel = Services.Resolve<IDebugPanel>();
        
        Tabs = new DebugTabsContainer(debugPanel);
        Tools = new DebugToolsContainer(debugPanel);
    }

    [MethodImpl(256)]
    private static void Register_Settings()
    {
        Services.RegisterInstance(KBootSettings.CurrentSettings);
    }
    
    [MethodImpl(256)]
    private static void Register_EventBus()
    {
        Services.RegisterInstance(KBootSettings.EventBusImpl);
    }
    
    [MethodImpl(256)]
    private static void Register_Commands()
    {
        Services.RegisterInstance(KBootSettings.Commands);
    }

    [MethodImpl(256)]
    private static void Register_VisualParameters()
    {
        Services.RegisterInstance(KBootSettings.VisualParameters);
    }
    
    private static void Register_ThemeDatabase()
    {
        Services.RegisterInstance(KBootSettings.ThemeDatabase);
        
        var themeDatabase = Services.Resolve<ThemeDatabase>();
        
        themeDatabase.TrySetTheme(KBootSettings.CurrentSettings.UI.Styling.Theme);
    }
    
    private static void Register_DebugCamera()
    {
        if (KBootSettings.CurrentSettings.UI.Setup.Canvas.RenderMode == RenderMode.ScreenSpaceCamera &&
            KBootSettings.CurrentSettings.UI.Setup.Canvas.DebugCamera)
        {
            var camera = Object.Instantiate(KBootSettings.CurrentSettings.UI.Setup.Canvas.DebugCamera, _container);
            
            camera.name = "Debug Camera";
            camera.cullingMask = 1 << KBootSettings.CurrentSettings.UI.Setup.Layer;
            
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
        Tabs = debugPanel?.Tabs;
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