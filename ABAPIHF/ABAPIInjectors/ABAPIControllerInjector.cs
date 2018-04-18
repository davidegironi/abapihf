#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Reflection;

namespace AB.API.HF
{
    public class ABAPIControllerInjector : IABAPIControllerInjector
    {
        public class Config : IABAPIControllerInjector
        {
            public Assembly Application { get; set; }
            public bool IsWebLoggerAccessEnabled { get; set; }
            public bool IsWebLoggerErrorsEnabled { get; set; }
            public bool IsWebLoggerExceptionsEnabled { get; set; }
            public bool IsPermissionsEnabled { get; set; }
            public bool IsSettingsEnabled { get; set; }
            public bool IsConcurrencyHelperEnabled { get; set; }
            public bool IsLoggerEventsEnabled { get; set; }
            public bool IsLoggerSQLEnabled { get; set; }
            public string TokenSecret { get; set; }
            public string TokenAudience { get; set; }
            public string TokenExpiresdaysString { get; set; }
            public string UsercacheExpiresdaysString { get; set; }
            public string APIModelConnectionString { get; set; }
            public string PermissionsConnectionString { get; set; }
            public string PermissionsRefreshhoursString { get; set; }
            public string SettingsConnectionString { get; set; }
            public string ConcurrencyHelperConnectionString { get; set; }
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

        protected IABAPIAgent _userAgent = null;
        protected Assembly _application = null;
        protected bool _isWebLoggerAccessEnabled = false;
        protected bool _isWebLoggerErrorsEnabled = false;
        protected bool _isWebLoggerExceptionsEnabled = false;
        protected bool _isPermissionsEnabled = false;
        protected bool _isSettingsEnabled = false;
        protected bool _isConcurrencyHelperEnabled = false;
        protected bool _isLoggerEventsEnabled = false;
        protected bool _isLoggerSQLEnabled = false;
        protected string _tokenSecret = null;
        protected string _tokenAudience = null;
        protected string _tokenExpiresdaysString = "60";
        protected string _usercacheExpiresdaysString = null;
        protected string _apiModelConnectionString = null;
        protected string _permissionsConnectionString = null;
        protected string _permissionsRefreshhoursString = null;
        protected string _settingsConnectionString = null;
        protected string _concurrencyHelperConnectionString = null;
        protected string _loggerEventsConnectionString = null;
        protected string _loggerSQLConnectionString = null;
        protected string _userLoginPath = null;
        protected object[] _userLoginArgs = null;
        protected IDictionary<string, object> _injObjects = null;

        public Assembly Application { get { return _application; } }
        public bool IsWebLoggerAccessEnabled { get { return _isWebLoggerAccessEnabled; } }
        public bool IsWebLoggerErrorsEnabled { get { return _isWebLoggerErrorsEnabled; } }
        public bool IsWebLoggerExceptionsEnabled { get { return _isWebLoggerExceptionsEnabled; } }
        public bool IsPermissionsEnabled { get { return _isPermissionsEnabled; } }
        public bool IsSettingsEnabled { get { return _isSettingsEnabled; } }
        public bool IsConcurrencyHelperEnabled { get { return _isConcurrencyHelperEnabled; } }
        public bool IsLoggerEventsEnabled { get { return _isLoggerEventsEnabled; } }
        public bool IsLoggerSQLEnabled { get { return _isLoggerSQLEnabled; } }
        public string TokenSecret { get { return _tokenSecret; } }
        public string TokenAudience { get { return _tokenAudience; } }
        public string TokenExpiresdaysString { get { return _tokenExpiresdaysString; } }
        public string UsercacheExpiresdaysString { get { return _usercacheExpiresdaysString; } }
        public string APIModelConnectionString { get { return _apiModelConnectionString; } }
        public string PermissionsConnectionString { get { return _permissionsConnectionString; } }
        public string PermissionsRefreshHoursString { get { return _permissionsRefreshhoursString; } }
        public string SettingsConnectionString { get { return _settingsConnectionString; } }
        public string ConcurrencyHelperConnectionString { get { return _concurrencyHelperConnectionString; } }
        public string LoggerEventsConnectionString { get { return _loggerEventsConnectionString; } }
        public string LoggerSQLConnectionString { get { return _loggerSQLConnectionString; } }
        public string UserLoginPath { get { return _userLoginPath; } }
        public object[] UserLoginArgs { get { return _userLoginArgs; } }
        public IABAPIAgent APIAgent { get { return _userAgent; } }
        public IDictionary<string, object> InjObjects { get { return _injObjects; } }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="application"></param>
        /// <param name="isWebLoggerAccessEnabled"></param>
        /// <param name="isWebLoggerErrorsEnabled"></param>
        /// <param name="isWebLoggerExceptionsEnabled"></param>
        /// <param name="isPermissionsEnabled"></param>
        /// <param name="isSettingsEnabled"></param>
        /// <param name="isConcurrencyHelperEnabled"></param>
        /// <param name="isLoggerEventsEnabled"></param>
        /// <param name="isLoggerSQLEnabled"></param>
        /// <param name="tokenSecret"></param>
        /// <param name="tokenAudience"></param>
        /// <param name="tokenExpiresdaysString"></param>
        /// <param name="usercacheExpiresdaysString"></param>
        /// <param name="apiModelConnectionString"></param>
        /// <param name="permissionsConnectionString"></param>
        /// <param name="permissionsRefreshhoursString"></param>
        /// <param name="settingsConnectionString"></param>
        /// <param name="concurrencyHelperConnectionString"></param>
        /// <param name="loggerEventsConnectionString"></param>
        /// <param name="loggerSQLConnectionString"></param>
        /// <param name="userLoginPath"></param>
        /// <param name="userLoginArgs"></param>
        /// <param name="injObjects"></param>
        public ABAPIControllerInjector(
            Assembly application,
            bool isWebLoggerAccessEnabled,
            bool isWebLoggerErrorsEnabled,
            bool isWebLoggerExceptionsEnabled,
            bool isPermissionsEnabled,
            bool isSettingsEnabled,
            bool isConcurrencyHelperEnabled,
            bool isLoggerEventsEnabled,
            bool isLoggerSQLEnabled,
            string tokenSecret,
            string tokenAudience,
            string tokenExpiresdaysString,
            string usercacheExpiresdaysString,
            string apiModelConnectionString,
            string permissionsConnectionString,
            string permissionsRefreshhoursString,
            string settingsConnectionString,
            string concurrencyHelperConnectionString,
            string loggerEventsConnectionString,
            string loggerSQLConnectionString,
            string userLoginPath,
            object[] userLoginArgs,
            IDictionary<string, object> injObjects)
        {
            this._application = application;
            this._isWebLoggerAccessEnabled = isWebLoggerAccessEnabled;
            this._isWebLoggerErrorsEnabled = isWebLoggerErrorsEnabled;
            this._isWebLoggerExceptionsEnabled = isWebLoggerExceptionsEnabled;
            this._isPermissionsEnabled = isPermissionsEnabled;
            this._isSettingsEnabled = isSettingsEnabled;
            this._isConcurrencyHelperEnabled = isConcurrencyHelperEnabled;
            this._isLoggerEventsEnabled = isLoggerEventsEnabled;
            this._isLoggerSQLEnabled = isLoggerSQLEnabled;
            this._tokenSecret = tokenSecret;
            this._tokenAudience = tokenAudience;
            this._tokenExpiresdaysString = tokenExpiresdaysString;
            this._usercacheExpiresdaysString = usercacheExpiresdaysString;
            this._apiModelConnectionString = apiModelConnectionString;
            this._permissionsConnectionString = permissionsConnectionString;
            this._permissionsRefreshhoursString = permissionsRefreshhoursString;
            this._settingsConnectionString = settingsConnectionString;
            this._concurrencyHelperConnectionString = concurrencyHelperConnectionString;
            this._loggerEventsConnectionString = loggerEventsConnectionString;
            this._loggerSQLConnectionString = loggerSQLConnectionString;
            this._userLoginPath = userLoginPath;
            this._userLoginArgs = userLoginArgs;
            this._injObjects = injObjects;

            Initialize();
        }

        /// <summary>
        /// Initialize the injector
        /// </summary>
        public virtual void Initialize()
        {
            Nullable<int> tokenExpiresdays = 60;
            if (!String.IsNullOrEmpty(_tokenExpiresdaysString))
                tokenExpiresdays = Convert.ToInt32(_tokenExpiresdaysString);
            Nullable<int> usercacheExpiresdays = null;
            if (!String.IsNullOrEmpty(_usercacheExpiresdaysString))
                usercacheExpiresdays = Convert.ToInt32(_usercacheExpiresdaysString);
            Nullable<int> permissionsRefreshhours = null;
            if (!String.IsNullOrEmpty(_permissionsRefreshhoursString))
                permissionsRefreshhours = Convert.ToInt32(_permissionsRefreshhoursString);

            _userAgent = new ABAPIAgent(
                _application,
                _tokenSecret,
                _tokenAudience,
                tokenExpiresdays,
                usercacheExpiresdays,
                _apiModelConnectionString,
                _permissionsConnectionString,
                permissionsRefreshhours,
                _settingsConnectionString,
                _userLoginPath,
                _userLoginArgs);
        }

        /// <summary>
        /// Build a new injector from config
        /// </summary>
        /// <param name="apiInjectorConfig"></param>
        /// <returns></returns>
        public static ABAPIControllerInjector BuildFromConfig(Config apiInjectorConfig)
        {
            return new ABAPIControllerInjector(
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
                apiInjectorConfig.InjObjects);
        }
    }
}