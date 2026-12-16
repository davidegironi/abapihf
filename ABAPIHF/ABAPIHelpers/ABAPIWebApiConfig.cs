#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace AB.API.HF
{
    public class ABAPIWebApiConfig
    {
        public static IHttpContextAccessor HttpContextAccessor { get; private set; }

        /// <summary>
        /// Register Services
        /// Call this as the first line in your register method
        /// </summary>
        /// <param name="services"></param>
        /// <param name="injectorConfig"></param>
        /// <param name="isWebLoggerAccessEnabled"></param>
        /// <param name="isWebLoggerExceptionsEnabled"></param>
        public static IMvcBuilder RegisterServices(IServiceCollection services, ABAPIControllerInjector.Config injectorConfig, bool isWebLoggerAccessEnabled, bool isWebLoggerExceptionsEnabled)
        {
            RegisterHttpContextAccessor(services);
            services.AddSingleton<IABAPIControllerInjector>(_ => ABAPIControllerInjector.BuildFromConfig(injectorConfig));

            IMvcBuilder mvcBuilder = services.AddMvc(options =>
            {
                options.ModelBinderProviders.Insert(0, new ABAPIHttpRequestMessageModelBinderProvider());
                options.OutputFormatters.Insert(0, new ABAPIHttpResponseMessageOutputFormatter());
                if (isWebLoggerAccessEnabled)
                    options.Filters.Add(new ABAPIAccessLogger());
                if (isWebLoggerExceptionsEnabled)
                    options.Filters.Add(new ABAPIExceptionHandler(isWebLoggerExceptionsEnabled));
            });

            return mvcBuilder.AddApplicationPart(typeof(ABAPIWebApiConfig).Assembly);
        }

        /// <summary>
        /// Main injector
        /// </summary>
        /// <param name="services"></param>
        /// <param name="apiInjectorConfig"></param>
        public static IServiceCollection Inject(IServiceCollection services, ABAPIControllerInjector.Config apiInjectorConfig)
        {
            RegisterHttpContextAccessor(services);
            services.AddSingleton<IABAPIControllerInjector>(_ => ABAPIControllerInjector.BuildFromConfig(apiInjectorConfig));
            return services;
        }

        private static void RegisterHttpContextAccessor(IServiceCollection services)
        {
            HttpContextAccessor = new HttpContextAccessor();
            services.AddSingleton<IHttpContextAccessor>(HttpContextAccessor);
        }

        /// <summary>
        /// Main injector
        /// </summary>
        /// <param name="services"></param>
        /// <param name="apiInjectorConfig"></param>
        public static IServiceCollection Inject(ABAPIControllerInjector.Config apiInjectorConfig, IServiceCollection services)
        {
            return Inject(services, apiInjectorConfig);
        }

        /// <summary>
        /// Map API routes using ASP.NET Core endpoint routing.
        /// </summary>
        /// <param name="endpoints"></param>
        /// <param name="baseUri"></param>
#if !NET472
        public static IEndpointRouteBuilder MapRoutes(IEndpointRouteBuilder endpoints, string baseUri)
        {
            string prefix = String.IsNullOrWhiteSpace(baseUri) ? String.Empty : baseUri.Trim('/');
            string routePrefix = String.IsNullOrEmpty(prefix) ? String.Empty : prefix + "/";

            endpoints.MapControllers();
            endpoints.MapControllerRoute(
                name: "DataActions",
                pattern: routePrefix + "{controller}/{action}");
            endpoints.MapControllerRoute(
                name: "DefaultApi",
                pattern: routePrefix + "{controller}/{id?}");
            endpoints.MapFallbackToController("{*path:nonfile}", "NotFound", "ABAPINotFound");

            return endpoints;
        }
#endif

    }
}
