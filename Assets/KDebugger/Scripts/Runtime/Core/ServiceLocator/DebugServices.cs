using System;
using System.Collections.Generic;
using KDebugger.Workflow;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KDebugger.Core.ServiceLocator
{
    /// <summary>
    /// A class that provides methods for registering and resolving debug services.
    /// </summary>
    public sealed class DebugServices
    {
        private readonly Dictionary<Type, IDebugService> _services = new Dictionary<Type, IDebugService>();

        public bool Has<TService>() where TService : IDebugService
        {
            return _services.ContainsKey(typeof(TService));
        }
        
        public bool Has(Type type)
        {
            return _services.ContainsKey(type);
        }
        
        /// <summary>
        /// Registers a debug service interface with its implementation.
        /// </summary>
        /// <typeparam name="TService">The debug service interface to register.</typeparam>
        /// <typeparam name="TImpl">The debug service implementation to register.</typeparam>
        /// <remarks>
        /// The implementation of the debug service is created using Activator.CreateInstance.
        /// </remarks>
        public void Register<TService, TImpl>() 
            where TService : IDebugService 
            where TImpl : TService
        {
            if (KDebug.CheckAndLogIfNotInitialized()) return;
            
            _services[typeof(TService)] = Activator.CreateInstance<TImpl>();
        }

        /// <summary>
        /// Registers an instance of a debug service interface.
        /// </summary>
        /// <typeparam name="TService">The debug service interface to register.</typeparam>
        /// <param name="instance">The instance of the debug service to register.</param>
        public void RegisterInstance<TService>(TService instance) 
            where TService : IDebugService
        {
            if (KDebug.CheckAndLogIfNotInitialized()) return;
            
            _services[typeof(TService)] = instance;
        }

        /// <summary>
        /// Registers a prefab as a debug service.
        /// </summary>
        /// <typeparam name="TService">The debug service interface to register.</typeparam>
        /// <typeparam name="TImpl">The debug service implementation to register.</typeparam>
        /// <param name="prefab">The prefab to register as a service.</param>
        /// <param name="parent">The parent transform to instantiate the prefab under.</param>
        /// <param name="name">The name to assign to the instantiated prefab.</param>
        public void RegisterPrefab<TService, TImpl>(TImpl prefab, Transform parent, string name)
            where TService : IDebugService
            where TImpl : DebugBehaviour, TService
        {
            if (KDebug.CheckAndLogIfNotInitialized()) return;

            var obj = Object.Instantiate(prefab, parent);
            obj.name = string.IsNullOrEmpty(name) ? obj.name : name;

            _services[typeof(TService)] = obj;
        }
        
        /// <summary>
        /// Resolves an instance of a service.
        /// </summary>
        /// <typeparam name="TService">The service to resolve.</typeparam>
        /// <returns>The resolved instance of the service.</returns>
        public TService Resolve<TService>(bool suspendError = false) 
            where TService : IDebugService
        {
            if (KDebug.CheckAndLogIfNotInitialized()) return default;

            if (_services.TryGetValue(typeof(TService), out var service))
            {
                return (TService)service;
            }

            if (!suspendError)
            {
                Debug.LogError($"[KDEBUGGER][SERVICES] Service {typeof(TService).Name} is not registered");
            }
            
            return default;
        }

        /// <summary>
        /// Resolves an instance of a service.
        /// </summary>
        /// <param name="service">The service type to resolve.</param>
        /// <param name="suspendError">Suspend error.</param>
        /// <returns>The resolved instance of the service.</returns>
        public IDebugService Resolve(Type service, bool suspendError = false)
        {
            if (KDebug.CheckAndLogIfNotInitialized()) return default;

            if (_services.TryGetValue(service, out var result))
            {
                return result;
            }

            if (!suspendError)
            {
                Debug.LogError($"[KDEBUGGER][SERVICES] Service {service.Name} is not registered");
            }
            
            return default;
        }
    }
}