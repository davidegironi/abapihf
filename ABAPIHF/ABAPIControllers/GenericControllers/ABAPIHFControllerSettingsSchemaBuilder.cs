#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AB.API.HF
{
    public class ABAPIHFControllerSettingsSchemaBuilder
    {
        /// <summary>
        /// Get the setting schema for the current application
        /// </summary>
        /// <returns></returns>
        public static IList<ABSettingsClient.SettingsSchema.Setting> GetSettingsSchema()
        {
            return new ABAPIHFControllerSettingsSchemaBuilder().BuildAndGetSettingsSchema();
        }

        /// <summary>
        /// Build a setting schema for the current application
        /// </summary>
        /// <returns></returns>
        public IList<ABSettingsClient.SettingsSchema.Setting> BuildAndGetSettingsSchema()
        {
            List<ABSettingsClient.SettingsSchema.Setting> ret = new List<ABSettingsClient.SettingsSchema.Setting>();

            Assembly a = Assembly.GetCallingAssembly();
            if (a != null)
            {
                string applicationName = a.GetName().Name;
                foreach (Type t in a.GetTypes().Where(t => typeof(GenericController).IsAssignableFrom(t)))
                {
                    IABAPIControllerInjector injector = new ABAPIControllerInjector(a, false, false, false, false, true, false, false, false, null, null, 0, null, null, null, null, null, null, null, null, null);
                    object instance = Activator.CreateInstance(t, injector);
                    if (instance != null)
                    {
                        MethodInfo m = t.GetMethod("GetSettingsSchema");
                        List<ABSettingsClient.SettingsSchema.Setting> settings = (List<ABSettingsClient.SettingsSchema.Setting>)m.Invoke(instance, null);
                        foreach (ABSettingsClient.SettingsSchema.Setting setting in settings)
                        {
                            if (!ret.Contains(setting))
                            {
                                ret.Add(setting);
                            }
                        }
                    }
                }
            }

            return ret;
        }

    }
}
