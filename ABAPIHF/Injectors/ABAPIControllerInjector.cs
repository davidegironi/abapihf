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
    public class ABAPIControllerInjector : IABAPIControllerInjector
    {
        protected IABAPIAgent _userAgent = null;
        protected Assembly _application = null;
        protected bool _isPermissionsEnabled = false;
        protected bool _isSettingsEnabled = false;
        protected bool _isLoggerEnabled = false;
        protected string _apiAgentConnectionString = null;
        protected string _permissionsConnectionString = null;
        protected string _settingsConnectionString = null;
        protected string _userLoginPath = null;
        protected object[] _userLoginArgs = null;
        protected IDictionary<string, object> _injObjects = null;

        public Assembly Application { get { return _application; } }
        public bool IsPermissionsEnabled { get { return _isPermissionsEnabled; } }
        public bool IsSettingsEnabled { get { return _isSettingsEnabled; } }
        public bool IsLoggerEnabled { get { return _isLoggerEnabled; } }
        public string PermissionsConnectionString { get { return _permissionsConnectionString; } }
        public string APIAgentConnectionString { get { return _apiAgentConnectionString; } }
        public string SettingsConnectionString { get { return _settingsConnectionString; } }
        public string UserLoginPath { get { return _userLoginPath; } }
        public object[] UserLoginArgs { get { return _userLoginArgs; } }
        public IABAPIAgent APIAgent { get { return _userAgent; } }
        public IDictionary<string, object> InjObjects { get { return _injObjects; } }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="application"></param>
        /// <param name="apiAgentConnectionString"></param>
        /// <param name="permissionsConnectionString"></param>
        /// <param name="settingsConnectionString"></param>
        /// <param name="userLoginPath"></param>
        /// <param name="userLoginArgs"></param>
        /// <param name="injObjects"></param>
        public ABAPIControllerInjector(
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
            this._application = application;
            this._isPermissionsEnabled = isPermissionsEnabled;
            this._isSettingsEnabled = isSettingsEnabled;
            this._isLoggerEnabled = isLoggerEnabled;
            this._apiAgentConnectionString = apiAgentConnectionString;
            this._permissionsConnectionString = permissionsConnectionString;
            this._settingsConnectionString = settingsConnectionString;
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
            _userAgent = new ABAPIAgent(
                _application,
                _apiAgentConnectionString,
                _permissionsConnectionString,
                _settingsConnectionString,
                _userLoginPath,
                _userLoginArgs);
        }
    }
}