using System;
using KDebugger.DebugPanel;
using KDebugger.Systems.CommandSystem;
using KDebugger.Utility;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// ReSharper disable once CheckNamespace
namespace KDebugger
{
    public static class KDebug
    {
        public static KDebugPanelTabs Tabs { get; private set; } = new KDebugPanelTabs();

        public static bool Initialized { get; private set; }

        public static KSettings Settings { get; private set; }
        public static KCommandHolder Commands { get; private set; }
        public static KDebugPanel DebugPanel { get; private set; }
        public static Transform Container { get; private set; }

        private static KDebugSettings _internalSettings;

        internal static KDebugSettings InternalSettings => _internalSettings
            ? _internalSettings
            : _internalSettings = Resources.Load<KDebugSettings>(KDebugConst.InternalSettingsPath);

        public static void Initialize()
        {
            if (Initialized) return;

            Container = new GameObject("[KDebugger]").transform;

            Object.DontDestroyOnLoad(Container.gameObject);

            Initialize_Settings();
            Initialize_Systems();
            Initialize_DebugPanel();
            Initialize_EventSystem();
            Initialize_Examples();

            Initialized = true;
        }

        private static void Initialize_Settings()
        {
            Settings = InternalSettings.CurrentSettings;
        }

        private static void Initialize_Systems()
        {
            Commands = new KCommandHolder();
        }

        private static void Initialize_EventSystem()
        {
            if (!Settings.UI.AutoGenEventSystem) return;

            KDebuggerUtility.EnsureEventSystem();

            SceneManager.sceneLoaded += (_, _) => KDebuggerUtility.EnsureEventSystem();
        }

        private static void Initialize_DebugPanel()
        {
            DebugPanel = Object.Instantiate(Resources.Load<KDebugPanel>(KDebugConst.DebugPanelPath), Container);
            DebugPanel.name = "Debug Panel";

            Commands.Add("DebugPanel.Show", DebugPanel.Show);
            Commands.Add("DebugPanel.Hide", DebugPanel.Hide);
            Commands.Add("DebugPanel.Toggle", DebugPanel.Toggle);
        }

        private static void Initialize_Examples()
        {
            if (!Settings.EnableExamples) return;

            var examplesContainer = new GameObject("Examples");
            examplesContainer.transform.SetParent(Container);

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (var type in assembly.GetTypes())
                {
                    if (type.IsAbstract || !type.IsClass || !type.IsSubclassOf(typeof(KExample))) continue;

                    var example = (KExample)examplesContainer.AddComponent(type);

                    try
                    {
                        example.Initialize();
                    }
                    catch (Exception e)
                    {
                        Object.Destroy(example);

                        Debug.LogException(e);
                    }
                }
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoInitializeDebugPanel()
        {
            if (InternalSettings.AutoInitialize)
            {
                Initialize();
            }
        }

        public sealed class KDebugPanelTabs
        {
        }
    }
}