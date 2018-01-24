#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Permissions;
using AB.Settings;
using System.Collections.Generic;

namespace AB.API.HF
{
    public interface IGenericController
    {
        IABAPIAgent APIAgent { get; }
        IDictionary<string, object> InjObjects { get; }
        ABAPIResponder APIResponder { get; }
        bool IsLogin { get; }
        ABPermissionsClient PermissionsClient { get; }
        ABSettingsClient SettingsClient { get; }
        void Setup();
        IList<ABPermissionsClient.PermissionsSchema.Permission> GetPermissionsSchema();
        IList<ABSettingsClient.SettingsSchema.Setting> GetSettingsSchema();
        bool CheckPermission(string application, string module, string permission);
        bool CheckPermission(string module, string permission);
        bool CheckPermission(string permission);
        string GetSetting(string application, string module, string setting);
        string GetSetting(string module, string setting);
        string GetSetting(string setting);
        bool SetSetting(string application, string module, string setting, string value);
        bool SetSetting(string module, string setting, string value);
        bool SetSetting(string setting, string value);
    }
}