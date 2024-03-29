using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using KDebugger.Core;
using KDebugger.Core.OnScreenMessages;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.DebugCamera;
using KDebugger.Services.Panel;
using KDebugger.Services.Settings;
using KDebugger.Services.Statistics;
using KDebugger.Services.Panel.Tabs;
using KDebugger.Setup;
using KDebugger.Utilities;
using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;
using Debug = UnityEngine.Debug;
using GarbageCollector = KDebugger.Core.GarbageCollector;
using Object = UnityEngine.Object;

#if UNITY_EDITOR && !KDEBUGGER_DEV
using UnityEditor;
#endif

// ReSharper disable once CheckNamespace
[Preserve]
[PublicAPI]
[DefaultExecutionOrder(-31999)]
public static class KDebug
{
    public static bool Initialized { get; private set; }
    
    public static DebugServices Services { get; private set; }
    public static DebugTabsContainer Tabs { get; private set; }
    public static DebugToolsContainer Tools { get; private set; }

    private static IDebugPanel _debugPanel;
    private static Transform _container;
    private static DebugMessagesController _screenMessagesController;
    
    internal static Transform Container => _container;
    internal static DebugMessagesController ScreenMessagesController => _screenMessagesController;
    
    /// <remarks>Method only for Editor!</remarks>
    [Conditional("UNITY_EDITOR")]
    internal static void ImportUserData()
    {
#if UNITY_EDITOR && !KDEBUGGER_DEV
        AssetDatabase.ImportAsset(AssetDatabase.GetAssetPath(Resources.Load("KDebugger/Internal/UserDataPackage")));
        
        AssetDatabase.Refresh();
#endif
    }
    
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoInit()
    {
        _container = new GameObject("[KDebugger]").AddComponent<DebugBehaviourUpdater>().transform;
        
        Object.DontDestroyOnLoad(_container.gameObject);
        
        _screenMessagesController = Object.Instantiate(KBootSettings.OnScreenMessagesControllerPrefab, _container);
        _screenMessagesController.name = "OnScreen Messages Controller";
        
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
        
        _container.gameObject.AddComponent<SetupLayer>().SetupForAllChildren = true;
        _container.hideFlags = KBootSettings.CurrentSettings.Project.HideInHierarchy
            ? HideFlags.HideInHierarchy
            : HideFlags.NotEditable;
        
        Services = new DebugServices();
        
        Register_Settings();
        
        Initialized = true;
        
        KBootSettings.ThemeDatabase.TrySetTheme(KBootSettings.CurrentSettings.UI.Styling.Theme);
        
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
        Register_Services();
        Register_CustomServices();
        Register_DebugPanel();
        
        Ensure_EventSystem();
        Ensure_MonoTools();
        
        if (KBootSettings.CurrentSettings.Project.CollectGarbageAfterStartup)
        {
            new GameObject("Garbage Collector").AddComponent<GarbageCollector>();
            new GameObject("Examples Creator").AddComponent<ExamplesCreator>();
        }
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
    
    #region KDebug.Log

    /// <summary>
    /// Displays a message in the console with the added categories.
    /// </summary>
    /// <param name="message">Message to output.</param>
    /// <param name="categories">Categories to add before output.</param>
    [HideInCallstack]
    public static void Log(string message, params string[] categories)
    {
        Log(LogType.Log, message, categories);
    }
    
    /// <summary>
    /// Displays a warning message in the console with the added categories.
    /// </summary>
    /// <param name="message">Message to output.</param>
    /// <param name="categories">Categories to add before output.</param>
    [HideInCallstack]
    public static void LogWarning(string message, params string[] categories)
    {
        Log(LogType.Warning, message, categories);
    }
    
    /// <summary>
    /// Displays a error message in the console with the added categories.
    /// </summary>
    /// <param name="message">Message to output.</param>
    /// <param name="categories">Categories to add before output.</param>
    [HideInCallstack]
    public static void LogError(string message, params string[] categories)
    {
        Log(LogType.Error, message, categories);
    }
    
    #endregion

    #region KDebug.AddOnScreenDebugMessage

    /// <summary>
    /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
    /// Adds a string with a debug message to the screen.
    /// </summary>
    /// <remarks>
    /// Will duplicate every call because there is no key (key == 0).
    /// </remarks>
    /// <param name="key">A unique key to prevent the same message from being added multiple times.</param>
    /// <param name="timeToDisplay">How long to display the message, in seconds. Cannot be less than 0.</param>
    /// <param name="debugMessage">The message to display.</param>
    /// <param name="displayColor">The color to display the text in.</param>
    /// <param name="textSize">The size of the message text.</param>
    public static void AddOnScreenDebugMessage(int key, float timeToDisplay, string debugMessage, Color displayColor = default, 
        uint textSize = 0)
    {
        _screenMessagesController.AddOrUpdateDebugMessage(key, timeToDisplay, debugMessage, false, displayColor, textSize);
    }
    
    /// <summary>
    /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
    /// Adds a string with a debug message to the screen. <br/>
    /// </summary>
    /// <remarks>
    /// Will duplicate every call because there is no key (key == 0).
    /// </remarks>
    /// <param name="timeToDisplay">How long to display the message, in seconds. Cannot be less than 0.</param>
    /// <param name="debugMessage">The message to display.</param>
    /// <param name="newerOnTop">Should there be a message at the top?</param>
    /// <param name="displayColor">The color to display the text in.</param>
    /// <param name="textSize">The size of the message text.</param>
    public static void AddOnScreenDebugMessage(float timeToDisplay, string debugMessage, bool newerOnTop = false, 
        Color displayColor = default, uint textSize = 0)
    {
        _screenMessagesController.AddOrUpdateDebugMessage(0, timeToDisplay, debugMessage, newerOnTop, displayColor, textSize);
    }

    /// <summary>
    /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
    /// Adds a string with a debug message to the screen.
    /// </summary>
    /// <remarks>
    /// Will duplicate every call because there is no key (key == 0).
    /// </remarks>
    /// <param name="key">A unique key to prevent the same message from being added multiple times.</param>
    /// <param name="debugMessage">The message to display.</param>
    /// <param name="expression">If the condition returns false, debug message will be deleted.</param>
    /// <param name="displayColor">The color to display the text in.</param>
    /// <param name="textSize">The size of the message text.</param>
    public static void AddOnScreenDebugMessage(int key, string debugMessage, Func<bool> expression, 
        Color displayColor = default, uint textSize = 0)
    {
        _screenMessagesController.AddOrUpdateDebugMessage(key, debugMessage, expression, false, displayColor, textSize);
    }
    
    /// <summary>
    /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
    /// Adds a string with a debug message to the screen. <br/>
    /// </summary>
    /// <remarks>
    /// Will duplicate every call because there is no key (key == 0).
    /// </remarks>
    /// <param name="debugMessage">The message to display.</param>
    /// <param name="expression">If the condition returns false, debug message will be deleted.</param>
    /// <param name="newerOnTop">Should there be a message at the top?</param>
    /// <param name="displayColor">The color to display the text in.</param>
    /// <param name="textSize">The size of the message text.</param>
    public static void AddOnScreenDebugMessage(string debugMessage, Func<bool> expression, bool newerOnTop = false, 
        Color displayColor = default, uint textSize = 0)
    {
        _screenMessagesController.AddOrUpdateDebugMessage(0, debugMessage, expression, newerOnTop, displayColor, textSize);
    }

    /// <summary>
    /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
    /// Adds a string with a debug message to the screen. <br/>
    /// </summary>
    /// <remarks>
    /// Will duplicate every call because there is no key (key == 0).
    /// </remarks>
    /// <param name="key">A unique key to prevent the same message from being added multiple times.</param>
    /// <param name="timeToDisplay">How long to display the message, in seconds. Cannot be less than 0.</param>
    /// <param name="pollingTime">Getter polling time.</param>
    /// <param name="debugMessageGetter">The getter message to display.</param>
    /// <param name="displayColor">The color to display the text in.</param>
    /// <param name="textSize">The size of the message text.</param>
    public static void AddOnScreenDebugMessage(int key, float timeToDisplay, float pollingTime, Func<string> debugMessageGetter,
        Color displayColor = default, uint textSize = 0)
    {
        _screenMessagesController.AddOrUpdateDebugMessage(key, timeToDisplay, pollingTime, debugMessageGetter, false, displayColor, textSize);
    }
    
    /// <summary>
    /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
    /// Adds a string with a debug message to the screen. <br/>
    /// </summary>
    /// <remarks>
    /// Will duplicate every call because there is no key (key == 0).
    /// </remarks>
    /// <param name="timeToDisplay">How long to display the message, in seconds. Cannot be less than 0.</param>
    /// <param name="pollingTime">Getter polling time.</param>
    /// <param name="debugMessageGetter">The getter message to display.</param>
    /// <param name="newerOnTop">Should there be a message at the top?</param>
    /// <param name="displayColor">The color to display the text in.</param>
    /// <param name="textSize">The size of the message text.</param>
    public static void AddOnScreenDebugMessage(float timeToDisplay, float pollingTime, Func<string> debugMessageGetter,
        bool newerOnTop = false, Color displayColor = default, uint textSize = 0)
    {
        _screenMessagesController.AddOrUpdateDebugMessage(0, timeToDisplay, pollingTime, debugMessageGetter, newerOnTop, displayColor, textSize);
    }
    
    /// <summary>
    /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
    /// Adds a string with a debug message to the screen.
    /// </summary>
    /// <remarks>
    /// Will duplicate every call because there is no key (key == 0).
    /// </remarks>
    /// <param name="key">A unique key to prevent the same message from being added multiple times.</param>
    /// <param name="pollingTime">Getter polling time.</param>
    /// <param name="debugMessageGetter">The getter message to display.</param>
    /// <param name="expression">If the condition returns false, debug message will be deleted.</param>
    /// <param name="displayColor">The color to display the text in.</param>
    /// <param name="textSize">The size of the message text.</param>
    public static void AddOnScreenDebugMessage(int key, float pollingTime, Func<string> debugMessageGetter, Func<bool> expression,
        Color displayColor = default, uint textSize = 0)
    {
        _screenMessagesController.AddOrUpdateDebugMessage(key, pollingTime, debugMessageGetter, expression, false, displayColor, textSize);
    }
    
    /// <summary>
    /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
    /// Adds a string with a debug message to the screen. <br/>
    /// </summary>
    /// <remarks>
    /// Will duplicate every call because there is no key (key == 0).
    /// </remarks>
    /// <param name="pollingTime">Getter polling time.</param>
    /// <param name="debugMessageGetter">The getter message to display.</param>
    /// <param name="expression">If the condition returns false, debug message will be deleted.</param>
    /// <param name="newerOnTop">Should there be a message at the top?</param>
    /// <param name="displayColor">The color to display the text in.</param>
    /// <param name="textSize">The size of the message text.</param>
    public static void AddOnScreenDebugMessage(float pollingTime, Func<string> debugMessageGetter, Func<bool> expression,
        bool newerOnTop = false, Color displayColor = default, uint textSize = 0)
    {
        _screenMessagesController.AddOrUpdateDebugMessage(0, pollingTime, debugMessageGetter, expression, false, displayColor, textSize);
    }
    
    /// <summary>
    /// Deletes the debug message, if any.
    /// </summary>
    /// <param name="key">The key of the unique message to be deleted.</param>
    public static void RemoveOnScreenMessage(int key)
    {
        _screenMessagesController.RemoveDebugMessage(key);
    }

    #endregion
    
    #region Public Methods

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
    
    [HideInCallstack]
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
    
    private static void Ensure_EventSystem()
    {
        if (!KBootSettings.CurrentSettings.UI.AutoGenEventSystem) return;

        KDebuggerUtility.EnsureEventSystem();

        SceneManager.sceneLoaded += (scene, mode) => KDebuggerUtility.EnsureEventSystem();
    }

    private static void Ensure_MonoTools()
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
                            var res = Resources.Load(attribute.Path);
                            
                            if (!res) continue;
                            
                            Object.Instantiate(res, examplesContainer.transform);
                        }
                    }
                }
            }
        }
    }

    private static void Ensure_Examples()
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
        Register_VisualParameters();
        Register_DebugCamera();
        Register_DebugStatistics();
    }
    
    private static void Register_DebugPanel()
    {
        var debugPanel = Object.Instantiate(KBootSettings.DebugPanelPrefab, _container, false);
        debugPanel.name = "Debug Panel";
        
        Tabs = new DebugTabsContainer(debugPanel);
        Tools = new DebugToolsContainer(debugPanel);
        
        _debugPanel = debugPanel;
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
    
    [MethodImpl(256)]
    private static void Register_CustomServices()
    {
        foreach (var service in KBootSettings.CustomServices)
        {
            Services.RegisterInstance(service);
        }
    }

    [MethodImpl(256)]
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
    
    [MethodImpl(256)]
    private static void Register_DebugStatistics()
    {
        var instance = new GameObject("Debug Statistics").AddComponent<DebugStatistics>();
        instance.transform.SetParent(_container);
        
        Services.RegisterInstance<IDebugStatistics>(instance);
    }

    #endregion
    
    private sealed class ExamplesCreator : MonoBehaviour
    {
        private void Start()
        {
            Ensure_Examples();
            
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