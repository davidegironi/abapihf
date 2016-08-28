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
        public static void RegisterTypes(
            UnityContainer container,
            HttpConfiguration config,
            Assembly application,
            bool isPermissionsEnabled,
            bool isSettingsEnabled,
            bool isLoggerEnabled,
            string apiAgentConnectionString,
            string permissionsConnectionString,
            string settingsConnectionString,
            string userLoginPath,
            object[] userLoginArgs,
            IDictionary<string, object> injObjects)
        {
            container.RegisterType<IABAPIControllerInjector, ABAPIControllerInjector>(new ContainerControlledLifetimeManager(),
                new InjectionConstructor(application, isPermissionsEnabled, isSettingsEnabled, isLoggerEnabled, apiAgentConnectionString, permissionsConnectionString, settingsConnectionString, userLoginPath, userLoginArgs, injObjects));
        }
    }
}
