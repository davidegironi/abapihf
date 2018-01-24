#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Web.Http.Dependencies;
using Unity;
using Unity.Exceptions;

namespace AB.API.HF
{
    public class ABAPIUnityResolver : IDependencyResolver
    {
        /// <summary>
        /// Unity container
        /// </summary>
        protected IUnityContainer container;

        /// <summary>
        /// Contructor
        /// </summary>
        /// <param name="container"></param>
        public ABAPIUnityResolver(IUnityContainer container)
        {
            this.container = container;
        }

        /// <summary>
        /// Get service of type
        /// </summary>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        public object GetService(Type serviceType)
        {
            if (container == null)
                return null;

            try
            {
                return container.Resolve(serviceType);
            }
            catch (ResolutionFailedException)
            { }

            return null;
        }

        /// <summary>
        /// Get all services of type
        /// </summary>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        public IEnumerable<object> GetServices(Type serviceType)
        {
            if (container == null)
                return null;

            try
            {
                return container.ResolveAll(serviceType);
            }
            catch (ResolutionFailedException)
            { }

            return new List<object>();
        }

        /// <summary>
        /// Begin scope
        /// </summary>
        /// <returns></returns>
        public IDependencyScope BeginScope()
        {
            if (container == null)
                return null;

            IUnityContainer child = container.CreateChildContainer();
            return new ABAPIUnityResolver(child);
        }

        /// <summary>
        /// Dispose
        /// </summary>
        public void Dispose()
        {
            if (container == null)
                return;

            container.Dispose();
        }
    }
}