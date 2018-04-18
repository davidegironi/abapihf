#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Collections.Generic;
using System.Reflection;

namespace AB.API.HF
{
    public interface IABAPIControllerInjector
    {
        Assembly Application { get; }
        bool IsWebLoggerAccessEnabled { get; }
        bool IsWebLoggerErrorsEnabled { get; }
        bool IsWebLoggerExceptionsEnabled { get; }
        bool IsPermissionsEnabled { get; }
        bool IsSettingsEnabled { get; }
        bool IsConcurrencyHelperEnabled { get; }
        bool IsLoggerEventsEnabled { get; }
        bool IsLoggerSQLEnabled { get; }
        string TokenSecret { get; }
        string TokenAudience { get; }
        string TokenExpiresdaysString { get; }
        string UsercacheExpiresdaysString { get; }
        string APIModelConnectionString { get; }
        string PermissionsConnectionString { get; }
        string SettingsConnectionString { get; }
        string ConcurrencyHelperConnectionString { get; }
        string LoggerEventsConnectionString { get; }
        string LoggerSQLConnectionString { get; }
        string UserLoginPath { get; }
        object[] UserLoginArgs { get; }
        IABAPIAgent APIAgent { get; }
        IDictionary<string, object> InjObjects { get; }
    }
}
