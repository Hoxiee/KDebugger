using System;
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
        /// <summary>
        /// Registers a debug service interface with its implementation.
        /// </summary>
        /// <typeparam name="TService">The debug service interface to register.</typeparam>
        /// <typeparam name="TImpl">The debug service implementation to register.</typeparam>
        /// <remarks>
        /// The implementation of the debug service is created using Activator.CreateInstance.
        /// </remarks>
        public void Register<TService, TImpl>() where TService : IDebugService where TImpl : TService
        {
            if (!KDebugIsInitialized()) return;
            
            Implementation<TService>.ServiceInstance = Activator.CreateInstance<TImpl>();
        }
        
        /// <summary>
        /// Registers an instance of a debug service interface.
        /// </summary>
        /// <typeparam name="TService">The debug service interface to register.</typeparam>
        /// <param name="instance">The instance of the debug service to register.</param>
        public void RegisterInstance<TService>(TService instance) where TService : IDebugService
        {
            if (!KDebugIsInitialized()) return;
            
            Implementation<TService>.ServiceInstance = instance;
        }
        
        /// <summary>
        /// Registers a prefab as a debug service.
        /// </summary>
        /// <typeparam name="TService">The debug service interface to register.</typeparam>
        /// <param name="prefab">The debug prefab to register as a service.</param>
        /// <param name="parent">The parent transform to instantiate the debug prefab under.</param>
        /// <param name="name">The name to assign to the instantiated debug prefab.</param>
        public void RegisterPrefab<TService>(TService prefab, Transform parent, string name) 
            where TService : DebugBehaviour, IDebugService
        {
            if (!KDebugIsInitialized()) return;
            
            var obj = Object.Instantiate(prefab, parent);
            obj.name = string.IsNullOrEmpty(name) ? obj.name : name;
            
            Implementation<TService>.ServiceInstance = obj;
        }
        
        /// <summary>
        /// Resolves an instance of a debug service interface.
        /// </summary>
        /// <typeparam name="TService">The debug service interface to resolve.</typeparam>
        /// <returns>The resolved instance of the debug service interface.</returns>
        public TService Resolve<TService>() where TService : IDebugService
        {
            if (!KDebugIsInitialized()) return default;
            
            return Implementation<TService>.ServiceInstance;
        }
        
        /// <summary>
        /// Resolves an instance of a debug service interface.
        /// </summary>
        /// <param name="service">The debug service interface to resolve.</param>
        /// <returns>The resolved instance of the debug service interface.</returns>
        public IDebugService Resolve(IDebugService service)
        {
            if (!KDebugIsInitialized()) return default;
            
            return Implementation<IDebugService>.ServiceInstance;
        }

        private static bool KDebugIsInitialized()
        {
            if (!KDebug.Initialized)
            {
                Debug.LogError("KDebug is not initialized");
            }
            
            return KDebug.Initialized;
        }
        
        private static class Implementation<TService> where TService : IDebugService
        {
            public static TService ServiceInstance;
        }
    }
}