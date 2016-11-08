#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Permissions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AB.API.HF
{
    public class ABAPIHFControllerPermissionsSchemaBuilder
    {

        /// <summary>
        /// Get the permission schema for the current application
        /// </summary>
        /// <returns></returns>
        public static IList<ABPermissionsClient.PermissionsSchema.Permission> GetPermissionsSchema()
        {
            return new ABAPIHFControllerPermissionsSchemaBuilder().BuildAndGetPermissionsSchema();
        }

        /// <summary>
        /// Build a permission schema for the current application
        /// </summary>
        /// <returns></returns>
        public IList<ABPermissionsClient.PermissionsSchema.Permission> BuildAndGetPermissionsSchema()
        {
            List<ABPermissionsClient.PermissionsSchema.Permission> ret = new List<ABPermissionsClient.PermissionsSchema.Permission>();

            Assembly a = Assembly.GetCallingAssembly();
            if (a != null)
            {
                string applicationName = a.GetName().Name;
                foreach (Type t in a.GetTypes().Where(t => typeof(GenericController).IsAssignableFrom(t)))
                {
                    IABAPIControllerInjector injector = new ABAPIControllerInjector(a, false, false, false, true, false, false, false, false, null, null, 0, null, null, null, null, null, null, null, null, null);
                    object instance = Activator.CreateInstance(t, injector);
                    if (instance != null)
                    {
                        MethodInfo m = t.GetMethod("GetPermissionsSchema");
                        List<ABPermissionsClient.PermissionsSchema.Permission> permissions = (List<ABPermissionsClient.PermissionsSchema.Permission>)m.Invoke(instance, null);
                        foreach (ABPermissionsClient.PermissionsSchema.Permission permission in permissions)
                        {
                            if (!ret.Contains(permission))
                            {
                                ret.Add(permission);
                            }
                        }
                    }
                }
            }

            return ret;
        }

    }
}
