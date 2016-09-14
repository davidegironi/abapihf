#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using Microsoft.Practices.Unity;
using System.Collections.Generic;
using System.Reflection;

namespace AB.API.HF
{
    public static class ABAPIInjectorInitializer
    {
        public class Config : IABAPIControllerInjector
        {
            public Assembly Application { get; set; }
            public bool IsWebLoggerAccessEnabled { get; set; }
            public bool IsWebLoggerErrorsEnabled { get; set; }
            public bool IsWebLoggerExceptionsEnabled { get; set; }
            public bool IsPermissionsEnabled { get; set; }
            public bool IsSettingsEnabled { get; set; }
            public bool IsLoggerEventsEnabled { get; set; }
            public bool IsLoggerSQLEnabled { get; set; }
            public string APIAgentConnectionString { get; set; }
            public string PermissionsConnectionString { get; set; }
            public string SettingsConnectionString { get; set; }
            public string LoggerEventsConnectionString { get; set; }
            public string LoggerSQLConnectionString { get; set; }
            public object[] UserLoginArgs { get; set; }
            public string UserLoginPath { get; set; }
            public IDictionary<string, object> InjObjects { get; set; }

            /// <summary>
            /// Do not intialize this
            /// </summary>
            public IABAPIAgent APIAgent { get; set; }
        }

        /// <summary>
        /// Register types for API Injector
        /// </summary>
        /// <param name="container"></param>
        /// <param name="apiInjectorConfig"></param>
        public static void RegisterTypes(UnityContainer container, Config apiInjectorConfig)
        {
            container.RegisterType<IABAPIControllerInjector, ABAPIControllerInjector>(new ContainerControlledLifetimeManager(),
                new InjectionConstructor(
                    apiInjectorConfig.Application,
                    apiInjectorConfig.IsWebLoggerAccessEnabled,
                    apiInjectorConfig.IsWebLoggerErrorsEnabled,
                    apiInjectorConfig.IsWebLoggerExceptionsEnabled,
                    apiInjectorConfig.IsPermissionsEnabled,
                    apiInjectorConfig.IsSettingsEnabled,
                    apiInjectorConfig.IsLoggerEventsEnabled,
                    apiInjectorConfig.IsLoggerSQLEnabled,
                    apiInjectorConfig.APIAgentConnectionString,
                    apiInjectorConfig.PermissionsConnectionString,
                    apiInjectorConfig.SettingsConnectionString,
                    apiInjectorConfig.LoggerEventsConnectionString,
                    apiInjectorConfig.LoggerSQLConnectionString,
                    apiInjectorConfig.UserLoginPath,
                    apiInjectorConfig.UserLoginArgs,
                    apiInjectorConfig.InjObjects));
        }
    }
}
