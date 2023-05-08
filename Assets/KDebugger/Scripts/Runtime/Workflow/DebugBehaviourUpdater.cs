using System.Collections.Generic;
using UnityEngine;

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
            for (var i = 0; i < _behaviours.Count; i++)
            {
                if (!CanUpdate(_behaviours[i])) continue;

                _behaviours[i].OnTick();
            }
        }
        
        private void FixedUpdate()
        {
            for (var i = 0; i < _behaviours.Count; i++)
            {
                if (!CanUpdate(_behaviours[i])) continue;

                _behaviours[i].OnFixedTick();
            }
        }
        
        private void LateUpdate()
        {
            for (var i = 0; i < _behaviours.Count; i++)
            {
                if (!CanUpdate(_behaviours[i])) continue;

                _behaviours[i].OnLateTick();
            }
        }
        
        public static void AddToLoop(DebugBehaviour behaviour)
        {
            _instance._behaviours.Add(behaviour);
        }
        
        public static void RemoveFromLoop(DebugBehaviour behaviour)
        {
            _instance._behaviours.Remove(behaviour);
        }

        public static bool CanUpdate(DebugBehaviour behaviour)
        {
            if (behaviour.WorkIfDisabled)
            {
                return true;
            }

            return behaviour.gameObject.activeSelf && behaviour.isActiveAndEnabled;
        }
    }
}