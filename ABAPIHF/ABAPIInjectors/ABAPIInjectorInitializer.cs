#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using Microsoft.Practices.Unity;
using System.Collections.Generic;
using System.Reflection;
using System.Web.Http;

namespace AB.API.HF
{
    public static class ABAPIInjectorInitializer
    {
        /// <summary>
        /// Register types for API Injector
        /// </summary>
        /// <param name="container"></param>
        /// <param name="config"></param>
        /// <param name="application"></param>
        /// <param name="isWebLoggerAccessEnabled"></param>
        /// <param name="isWebLoggerErrorsEnabled"></param>
        /// <param name="isWebLoggerExceptionsEnabled"></param>
        /// <param name="isPermissionsEnabled"></param>
        /// <param name="isSettingsEnabled"></param>
        /// <param name="isLoggerEventsEnabled"></param>
        /// <param name="isLoggerSQLEnabled"></param>
        /// <param name="apiAgentConnectionString"></param>
        /// <param name="permissionsConnectionString"></param>
        /// <param name="settingsConnectionString"></param>
        /// <param name="loggerEventsConnectionString"></param>
        /// <param name="loggerSQLConnectionString"></param>
        /// <param name="userLoginPath"></param>
        /// <param name="userLoginArgs"></param>
        /// <param name="injObjects"></param>
        public static void RegisterTypes(
            UnityContainer container,
            HttpConfiguration config,
            Assembly application,
            bool isWebLoggerAccessEnabled,
            bool isWebLoggerErrorsEnabled,
            bool isWebLoggerExceptionsEnabled,
            bool isPermissionsEnabled,
            bool isSettingsEnabled,
            bool isLoggerEventsEnabled,
            bool isLoggerSQLEnabled,
            string apiAgentConnectionString,
            string permissionsConnectionString,
            string settingsConnectionString,
            string loggerEventsConnectionString,
            string loggerSQLConnectionString,
            string userLoginPath,
            object[] userLoginArgs,
            IDictionary<string, object> injObjects)
        {
            container.RegisterType<IABAPIControllerInjector, ABAPIControllerInjector>(new ContainerControlledLifetimeManager(),
                new InjectionConstructor(application, isWebLoggerAccessEnabled, isWebLoggerErrorsEnabled, isWebLoggerExceptionsEnabled, isPermissionsEnabled, isSettingsEnabled, isLoggerEventsEnabled, isLoggerSQLEnabled, apiAgentConnectionString, permissionsConnectionString, settingsConnectionString, loggerEventsConnectionString, loggerSQLConnectionString, userLoginPath, userLoginArgs, injObjects));
        }
    }
}
