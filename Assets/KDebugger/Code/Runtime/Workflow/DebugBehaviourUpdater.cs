using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Profiling;

#if UNITY_EDITOR
using KDebugger.Core;
using UnityEditor;
#endif

namespace KDebugger.Workflow
{
    [DisallowMultipleComponent]
    internal sealed class DebugBehaviourUpdater : MonoBehaviour
    {
        private static DebugBehaviourUpdater _instance;

        private readonly List<DebugBehaviour> _behaviours = new List<DebugBehaviour>(64);
        
        private void Awake()
        {
            if (_instance)
            {
                Destroy(this);
            }
            else
            {
                _instance = this;
            }
        }
        
        private void Update()
        {
            Profiler.BeginSample("KDebugger.Update");
            
            for (var i = 0; i < _behaviours.Count; i++)
            {
                if (!CanUpdate(_behaviours[i])) continue;

                _behaviours[i].OnTick();
            }
            
            Profiler.EndSample();
        }
        
        private void FixedUpdate()
        {
            Profiler.BeginSample("KDebugger.FixedUpdate");

            for (var i = 0; i < _behaviours.Count; i++)
            {
                if (!CanUpdate(_behaviours[i])) continue;

                _behaviours[i].OnFixedTick();
            }
            
            Profiler.EndSample();
        }
        
        private void LateUpdate()
        {
            Profiler.BeginSample("KDebugger.LateUpdate");

            for (var i = 0; i < _behaviours.Count; i++)
            {
                if (!CanUpdate(_behaviours[i])) continue;

                _behaviours[i].OnLateTick();
            }
            
            Profiler.EndSample();
        }
        
#if UNITY_EDITOR
        private void OnApplicationQuit()
        {
            if (EditorPrefs.HasKey($"{KBootSettings.ProjectID}_RestartRequest"))
            {
                EditorPrefs.DeleteKey($"{KBootSettings.ProjectID}_RestartRequest");
                
                EditorApplication.EnterPlaymode();
            }
        }
#endif

        internal static void Dispose()
        {
            _instance._behaviours.Clear();
        }

        [MethodImpl(256)]
        internal static void AddToLoop(DebugBehaviour behaviour)
        {
            _instance._behaviours.Add(behaviour);
        }

        [MethodImpl(256)]
        internal static void RemoveFromLoop(DebugBehaviour behaviour)
        {
            _instance._behaviours.Remove(behaviour);
        }

        [MethodImpl(256)]
        internal static bool CanUpdate(DebugBehaviour behaviour)
        {
            return behaviour.gameObject.activeSelf && behaviour.isActiveAndEnabled;
        }

        [PublicAPI]
        public static class CoroutineRunner
        {
            public static Coroutine Run(IEnumerator routine)
            {
                return _instance.StartCoroutine(routine);
            }
            
            public static Coroutine Run(string methodName)
            {
                return _instance.StartCoroutine(methodName);
            }
            
            public static Coroutine Run(string methodName, object value)
            {
                return _instance.StartCoroutine(methodName, value);
            }
            
            public static void Stop(Coroutine routine)
            {
                _instance.StopCoroutine(routine);
            }
        }
    }
}