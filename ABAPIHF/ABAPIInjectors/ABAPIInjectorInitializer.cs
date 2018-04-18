#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using Unity;
using Unity.Injection;
using Unity.Lifetime;

namespace AB.API.HF
{
    public static class ABAPIInjectorInitializer
    {
        /// <summary>
        /// Register types for API Injector
        /// </summary>
        /// <param name="container"></param>
        /// <param name="apiInjectorConfig"></param>
        public static void RegisterTypes(UnityContainer container, ABAPIControllerInjector.Config apiInjectorConfig)
        {
            container.RegisterType<IABAPIControllerInjector, ABAPIControllerInjector>(new ContainerControlledLifetimeManager(),
                new InjectionConstructor(
                    apiInjectorConfig.Application,
                    apiInjectorConfig.IsWebLoggerAccessEnabled,
                    apiInjectorConfig.IsWebLoggerErrorsEnabled,
                    apiInjectorConfig.IsWebLoggerExceptionsEnabled,
                    apiInjectorConfig.IsPermissionsEnabled,
                    apiInjectorConfig.IsSettingsEnabled,
                    apiInjectorConfig.IsConcurrencyHelperEnabled,
                    apiInjectorConfig.IsLoggerEventsEnabled,
                    apiInjectorConfig.IsLoggerSQLEnabled,
                    apiInjectorConfig.TokenSecret,
                    apiInjectorConfig.TokenAudience,
                    apiInjectorConfig.TokenExpiresdaysString,
                    apiInjectorConfig.UsercacheExpiresdaysString,
                    apiInjectorConfig.APIModelConnectionString,
                    apiInjectorConfig.PermissionsConnectionString,
                    apiInjectorConfig.PermissionsRefreshhoursString,
                    apiInjectorConfig.SettingsConnectionString,
                    apiInjectorConfig.ConcurrencyHelperConnectionString,
                    apiInjectorConfig.LoggerEventsConnectionString,
                    apiInjectorConfig.LoggerSQLConnectionString,
                    apiInjectorConfig.UserLoginPath,
                    apiInjectorConfig.UserLoginArgs,
                    apiInjectorConfig.InjObjects));
        }
    }
}
