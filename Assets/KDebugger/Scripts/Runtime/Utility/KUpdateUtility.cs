using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

namespace KDebugger.Utility
{
    public static class KUpdateUtility
    {
        private static readonly List<Action> _earlyUpdate = new List<Action>(10);
        private static readonly List<Action> _preUpdate = new List<Action>(10);
        private static readonly List<Action> _fixedUpdate = new List<Action>(10);
        private static readonly List<Action> _update = new List<Action>(10);
        private static readonly List<Action> _preLateUpdate = new List<Action>(10);
        private static readonly List<Action> _postLateUpdate = new List<Action>(10);

        private static bool _wasInstalled;

        public static void AddUpdateEvent(UpdateEventType updateEventType, Action action)
        {
            if (action == null) return;

            switch (updateEventType)
            {
                case UpdateEventType.EarlyUpdate:
                    _earlyUpdate.Add(action);
                    break;
                case UpdateEventType.FixedUpdate:
                    _fixedUpdate.Add(action);
                    break;
                case UpdateEventType.PreUpdate:
                    _preUpdate.Add(action);
                    break;
                case UpdateEventType.Update:
                    _update.Add(action);
                    break;
                case UpdateEventType.PreLateUpdate:
                    _preLateUpdate.Add(action);
                    break;
                case UpdateEventType.PostLateUpdate:
                    _postLateUpdate.Add(action);
                    break;
            }
        }

        public static void RemoveUpdateEvent(UpdateEventType updateEventType, Action action)
        {
            if (action == null) return;

            switch (updateEventType)
            {
                case UpdateEventType.EarlyUpdate:
                    _preUpdate.Remove(action);
                    break;
                case UpdateEventType.FixedUpdate:
                    _fixedUpdate.Remove(action);
                    break;
                case UpdateEventType.PreUpdate:
                    _preUpdate.Remove(action);
                    break;
                case UpdateEventType.Update:
                    _update.Remove(action);
                    break;
                case UpdateEventType.PreLateUpdate:
                    _preLateUpdate.Remove(action);
                    break;
                case UpdateEventType.PostLateUpdate:
                    _postLateUpdate.Remove(action);
                    break;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Setup() 
        {
            if (_wasInstalled) return;
            
            var playerLoop = PlayerLoop.GetCurrentPlayerLoop();
            
            for (var i = 0; i < playerLoop.subSystemList.Length; i++) 
            {
                if (playerLoop.subSystemList[i].type == typeof(EarlyUpdate))
                {
                    playerLoop.subSystemList[i].updateDelegate += EarlyUpdate;
                }
                
                if (playerLoop.subSystemList[i].type == typeof(PreUpdate))
                {
                    playerLoop.subSystemList[i].updateDelegate += PreUpdate;
                }

                if (playerLoop.subSystemList[i].type == typeof(Update))
                {
                    playerLoop.subSystemList[i].updateDelegate += Update;
                }

                if (playerLoop.subSystemList[i].type == typeof(PreLateUpdate))
                {
                    playerLoop.subSystemList[i].updateDelegate += PreLateUpdate;
                }

                if (playerLoop.subSystemList[i].type == typeof(PostLateUpdate))
                {
                    playerLoop.subSystemList[i].updateDelegate += PostLateUpdate;
                }

                if (playerLoop.subSystemList[i].type == typeof(FixedUpdate))
                {
                    playerLoop.subSystemList[i].updateDelegate += FixedUpdate;
                }
            }

            PlayerLoop.SetPlayerLoop(playerLoop);
            
            _wasInstalled = true;
        }

        private static void EarlyUpdate()
        {
            for (var i = 0; i < _preUpdate.Count; i++)
            {
                _preUpdate[i].Invoke();
            }
        }

        private static void FixedUpdate()
        {
            for (var i = 0; i < _fixedUpdate.Count; i++)
            {
                _fixedUpdate[i].Invoke();
            }
        }

        private static void PreUpdate()
        {
            for (var i = 0; i < _preUpdate.Count; i++)
            {
                _preUpdate[i].Invoke();
            }
        }

        private static void Update()
        {
            for (var i = 0; i < _update.Count; i++)
            {
                _update[i].Invoke();
            }
        }

        private static void PreLateUpdate()
        {
            for (var i = 0; i < _preLateUpdate.Count; i++)
            {
                _preLateUpdate[i].Invoke();
            }
        }

        private static void PostLateUpdate()
        {
            for (var i = 0; i < _postLateUpdate.Count; i++)
            {
                _postLateUpdate[i].Invoke();
            }
        }
    }

    public enum UpdateEventType
    {
        EarlyUpdate = 2,
        FixedUpdate = 3,
        PreUpdate = 4,
        Update = 5,
        PreLateUpdate = 6,
        PostLateUpdate = 7,
    }
}