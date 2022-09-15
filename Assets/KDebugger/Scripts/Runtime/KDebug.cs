using System;
using Kato.KDebugger.Runtime.DebugPanel;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using Kato.KDebugger.Runtime.Utility;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Kato.KDebugger.Runtime
{
    public sealed class KDebug
    {
        private static KDebug _instance;

        public static KDebug Instance
        {
            get
            {
                if (!Initialized)
                {
                    Initialize();
                }

                return _instance;
            }
        }

        public static bool Initialized => _instance != null;

        public Transform Container { get; }
        public KDebugPanel DebugPanel { get; private set; }

        private KDebug()
        {
            Container = new GameObject("[KDebugger]").transform;

            Initialize_DebugPanel();
            Initialize_EventSystem();

            Object.DontDestroyOnLoad(Container.gameObject);
        }

        public static void Initialize()
        {
            if (Initialized) return;

            _instance = new KDebug();
            
            _instance.Initialize_Examples();
        }

        public T GetTabControl<T>(string tabId) where T : KTabControl
        {
            var tab = DebugPanel.TabController.GetTab(tabId);

            return tab ? tab.GetTabControl<T>() : null;
        }

        public void ShowDebugPanel()
        {
            DebugPanel.Open();
        }

        public void HideDebugPanel()
        {
            DebugPanel.Close();
        }

        private void Initialize_DebugPanel()
        {
            DebugPanel = Object.Instantiate(Resources.Load<KDebugPanel>(KDebugConst.DebugPanelPath), Container);
            DebugPanel.name = "Debug Panel";
        }

        private void Initialize_EventSystem()
        {
            if (!KSettings.Instance.AutoGenEventSystem) return;
            
            KDebuggerUtility.EnsureEventSystem();

            SceneManager.sceneLoaded += delegate
            {
                KDebuggerUtility.EnsureEventSystem();
            };
        }

        private void Initialize_Examples()
        {
            if (!KSettings.Instance.EnableExamples) return;

            var examplesContainer = new GameObject("Examples");
            examplesContainer.transform.SetParent(Container);

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (var type in assembly.GetTypes())
                {
                    if (type.IsAbstract || !type.IsClass || !type.IsSubclassOf(typeof(KExample))) continue;
                        
                    var example = (KExample) examplesContainer.AddComponent(type);

                    try
                    {
                        example.Initialize();
                    }
                    catch
                    {
                        Object.Destroy(example);
                    }
                }
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoInitializeDebugPanel()
        {
            if (KSettings.Instance.AutoInitialize && !Initialized)
            {
                Initialize();
            }
        }
    }
}