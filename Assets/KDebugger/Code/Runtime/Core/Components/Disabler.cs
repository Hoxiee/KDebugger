using UnityEngine;

namespace KDebugger.Core.Components
{
    [DefaultExecutionOrder(64000)]
    public sealed class Disabler : MonoBehaviour
    {
        [HideIf(ActionOnConditionFail.JustDisable, nameof(_onStart))]
        [SerializeField] private bool _onAwake;
        
        [HideIf(ActionOnConditionFail.JustDisable, nameof(_onAwake))]
        [SerializeField] private bool _onStart;

        [Space]
        [SerializeField] private GameObject _target;

        private void Awake()
        {
            if (_onAwake) _target.SetActive(false);
        }

        private void Start()
        {
            if (_onStart) _target.SetActive(false);
        }
    }
}