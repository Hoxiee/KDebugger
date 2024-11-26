using UnityEngine;

namespace KDebugger.Core.Components
{
    [DefaultExecutionOrder(64000)]
    public sealed class Disabler : MonoBehaviour
    {
        [SerializeField] private bool _onAwake;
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