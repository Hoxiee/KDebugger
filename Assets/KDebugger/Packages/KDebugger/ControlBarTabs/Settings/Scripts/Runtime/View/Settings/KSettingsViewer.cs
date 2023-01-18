using System;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using UnityEngine;

namespace KDebugger.Packages.KDebugger.ControlBarTabs.Settings.Scripts.Runtime.View.Settings
{
    [DisallowMultipleComponent]
    public sealed class KSettingsViewer : KMonoBehaviour
    {
        [SerializeField] private RectTransform _container;

        private void Awake()
        {
            AddDefaultParameters();
        }

        public KParameterBase AddParameter<T>(string name, string group, Func<T> getter, Action<T> setter)
        {
            return null;
        }

        public KParameterBase AddParameter<T>(string name, string group)
        {
            return null;
        }

        private void AddDefaultParameters()
        {
            const string groupUnity = "Unity";
            const string groupKDebugger = "KDebugger";

            AddParameter("Time scale", groupUnity, () => Time.timeScale, v => Time.timeScale = v);
        }
    }
}