using System;
using Kato.KDebugger.Runtime.DebugPanel;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using Kato.KDebugger.Runtime.Utility;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Kato.KDebugger.Runtime
{
    public static class KDebug
    {
        public static KDebugPanelTabs Tabs { get; private set; } = new KDebugPanelTabs();

        public static bool Initialized { get; private set; } = false;

        public static Transform Container { get; private set; }
        public static KDebugPanel DebugPanel { get; private set; }

        public static void Initialize()
        {
            if (Initialized) return;
            
            Container = new GameObject("[KDebugger]").transform;
            
            Object.DontDestroyOnLoad(Container.gameObject);
            
            Initialize_DebugPanel();
            Initialize_EventSystem();
            Initialize_Examples();

            Initialized = true;
        }

        public static bool HasTabControl<T>(string tabId) where T : KTabControl
        {
            return GetTabControl<T>(tabId);
        }

        public static T GetTabControl<T>(string tabId) where T : KTabControl
        {
            var tab = DebugPanel.TabController.GetTab(tabId);

            return tab ? tab.GetTabControl<T>() : null;
        }

        private static void Initialize_DebugPanel()
        {
            DebugPanel = Object.Instantiate(Resources.Load<KDebugPanel>(KDebugConst.DebugPanelPath), Container);
            DebugPanel.name = "Debug Panel";
        }

        private static void Initialize_EventSystem()
        {
            if (!KSettings.Instance.AutoGenEventSystem) return;
            
            KDebuggerUtility.EnsureEventSystem();

            SceneManager.sceneLoaded += delegate
            {
                KDebuggerUtility.EnsureEventSystem();
            };
        }

        private static void Initialize_Examples()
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
                    catch (Exception e)
                    {
                        Object.Destroy(example);
                        Debug.LogError($"[KDebugger][Examples] Cannot create {example.name} examples:\n{e.Message}");
                    }
                }
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoInitializeDebugPanel()
        {
            if (KSettings.Instance.AutoInitialize)
            {
                Initialize();
            }
        }

        public sealed class KDebugPanelTabs { }
    }
}