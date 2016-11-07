#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using Microsoft.Practices.Unity;
using System;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;
using System.Web.Http.ExceptionHandling;

namespace AB.API.HF
{
    public class ABAPIWebApiConfig
    {
        /// <summary>
        /// Register Services
        /// Call this as the first line in your register method
        /// </summary>
        /// <param name="config"></param>
        /// <param name="isWebLoggerAccessEnabled"></param>
        /// <param name="isWebLoggerExceptionsEnabled"></param>
        public static void RegisterServices(HttpConfiguration config, bool isWebLoggerAccessEnabled, bool isWebLoggerExceptionsEnabled)
        {
            //register the exception handler
            config.Services.Replace(typeof(IExceptionHandler), new ABAPIExceptionHandler(isWebLoggerExceptionsEnabled));

            //register the logger access filter
            if (isWebLoggerAccessEnabled)
                config.Filters.Add(new ABAPIAccessLogger());

            //register not found responders
            config.Services.Replace(typeof(IHttpControllerSelector), new ABAPIHttpNotFoundAwareDefaultHttpControllerSelector(config));
            config.Services.Replace(typeof(IHttpActionSelector), new ABAPIHttpNotFoundAwareControllerActionSelector());

            //reload the app config on DEBUG
            ABAPIAppConfig.ChangeWebConfigOnDebug();
        }

        /// <summary>
        /// Main injector
        /// </summary>
        /// <param name="container"></param>
        /// <param name="config"></param>
        /// <param name="apiInjectorConfig"></param>
        public static void Inject(UnityContainer container, HttpConfiguration config, ABAPIControllerInjector.Config apiInjectorConfig)
        {
            ABAPIInjectorInitializer.RegisterTypes(container, apiInjectorConfig);
            config.DependencyResolver = new ABAPIUnityResolver(container);
        }

        /// <summary>
        /// Main injector
        /// </summary>
        /// <param name="config"></param>
        /// <param name="apiInjectorConfig"></param>
        public static void Inject(HttpConfiguration config, ABAPIControllerInjector.Config apiInjectorConfig)
        {
            UnityContainer container = new UnityContainer();
            Inject(container, config, apiInjectorConfig);
        }

        /// <summary>
        /// Map api routes
        /// </summary>
        /// <param name="config"></param>
        /// <param name="baseUri"></param>
        public static void MapRoutes(HttpConfiguration config, string baseUri)
        {
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DataActions",
                routeTemplate: (!String.IsNullOrEmpty(baseUri) ? baseUri + "/" : "") + "{controller}/{action}"
            );

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: (!String.IsNullOrEmpty(baseUri) ? baseUri + "/" : "") + "{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            config.Routes.MapHttpRoute(
                name: "NotFound",
                routeTemplate: "{*uri}",
                defaults: new { controller = "ABNotFound", action = "NotFound", httpMethod = "*" }
            );

        }

    }
}
