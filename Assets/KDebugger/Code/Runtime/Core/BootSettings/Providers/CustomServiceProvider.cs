using KDebugger.Core.ServiceLocator;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Core
{
    [CreateAssetMenu(menuName = MenuPaths.DEV_PROVIDERS + "Config/Custom Service Provider", fileName = "Custom Service Provider", order = MenuPaths.ITEM_ORDER_DEV)]
    public sealed class CustomServiceProvider : DebugScriptableObject
    {
        [PropertyType(typeof(IDebugService))]
        [SerializeField] private Object[] _services;
        
        public IDebugService[] Services
        {
            get
            {
                var services = new IDebugService[_services.Length];
                
                for (var i = 0; i < _services.Length; i++)
                {
                    services[i] = _services[i] as IDebugService;
                }
                
                return services;
            }
        }
    }
}