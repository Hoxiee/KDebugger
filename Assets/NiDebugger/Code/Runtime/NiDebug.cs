using System;
using System.Linq;
using JetBrains.Annotations;
using NiDebugger.Core;
using NiDebugger.Internal.Theme;
using NiDebugger.OnScreenLog;
using NiDebugger.Utility;
using NiDebugger.VContainer;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace NiDebugger
{
    [PublicAPI]
    public static partial class NiDebug
    {
        public static bool Initialized { get; private set; }
        
        internal static GameObject Root { get; private set; }
        internal static DebuggerLifetimeScope Scope { get; private set; }
        internal static DebuggerEntryPoint EntryPoint { get; private set; }
        
        private static string[] _disposeIgnore =
        {
            "OnScreenLog",
        };
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void PreAutoInit()
        {
            Root = new GameObject(Constants.Naming.ROOT_OBJECT); 
            
            Object.DontDestroyOnLoad(Root);
            
            CreateOnScreenLog();
            
            if (NiBootSettings.InitMode != NiBootSettings.InitializationMode.Automatic) return;
            
            Init();
        }
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void PostAutoInit()
        {
            if (NiBootSettings.InitMode != NiBootSettings.InitializationMode.Automatic) return;
            if (!NiSettings.Current.UI.AutoGenEventSystem) return;

            NiDebuggerUtility.EnsureEventSystem();
        }

        public static void Init(string accessCode = null)
        {
            if (Initialized) return;
            
            // Root.AddComponent<SetupLayer>().SetupForAllChildren = true;
            Root.hideFlags = NiSettings.Current.Project.HideInHierarchy
                ? HideFlags.HideInHierarchy
                : HideFlags.NotEditable;

            Initialized = true;
            
            Theme.GetOrCreateInstance().SetOrAddTheme(NiSettings.Current.UI.Styling.Theme);
            
            if (NiSettings.Current.UI.AutoGenEventSystem)
            {
                SceneManager.sceneLoaded += NiDebuggerUtility.EnsureEventSystem;
            }
            
            if (NiBootSettings.EnableAuth)
            {
                InitAuthScreen(accessCode);
            }
            else
            {
                InitDebugger();
            }
        }

        private static void InitAuthScreen(string accessCode = null)
        {
            // TODO: Make auth
            InitDebugger();
        }

        private static void InitDebugger()
        {
            Scope = Root.AddComponent<DebuggerLifetimeScope>();
        }

        public static void Dispose()
        {
            if (!Initialized) return;
            
            for (var i = 0; i < Root.transform.childCount; i++)
            {
                var child = Root.transform.GetChild(i);
                
                if (_disposeIgnore.Contains(child.gameObject.name)) continue;
                
                Object.Destroy(child.gameObject);
            }

            foreach (var item in Root.GetComponents<Behaviour>())
            {
                Object.Destroy(item);
            }

            Root.hideFlags = HideFlags.None;

            if (NiSettings.Current.UI.AutoGenEventSystem)
            {
                SceneManager.sceneLoaded -= NiDebuggerUtility.EnsureEventSystem;
            }
            
            EntryPoint.Dispose();
            EntryPoint = null;
            
            Scope = null;

            Root = null;
            
            Initialized = false;
            
            GC.Collect(2, GCCollectionMode.Forced);
            GC.Collect(2, GCCollectionMode.Forced);
        }
    }
}