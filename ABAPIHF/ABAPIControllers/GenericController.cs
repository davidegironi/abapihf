#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.DataConcurrencyHelper;
using AB.Logger;
using AB.Permissions;
using AB.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;

namespace AB.API.HF
{
    public class GenericController : ControllerBase, IGenericController
    {
        /// <summary>
        /// Permissions levels
        /// </summary>
        public enum PermissionsLevel { Disabled, Action };

        /// <summary>
        /// Main permissions
        /// </summary>
        public enum Permissions { View, Update };

        /// <summary>
        /// Get the API Agent
        /// </summary>
        public IABAPIAgent APIAgent { get { return _apiAgent; } }

        /// <summary>
        /// Get the Injected Objects
        /// </summary>
        public IDictionary<string, object> InjObjects { get { return _injObjects; } }

        /// <summary>
        /// Get the API Responder
        /// </summary>
        public ABAPIResponder APIResponder { get { return _apiResponder; } }

        /// <summary>
        /// Check if user is logged in
        /// </summary>
        public bool IsLogin { get { return _isLogin; } }

        /// <summary>
        /// Check if Permissions are enabled
        /// </summary>
        protected bool isPermissionsEnabled = true;

        /// <summary>
        /// Set permissions level
        /// </summary>
        protected PermissionsLevel permissionsLevel = PermissionsLevel.Action;

        /// <summary>
        /// Permission client
        /// </summary>
        public ABPermissionsClient PermissionsClient { get { return _permissionsClient; } }

        /// <summary>
        /// Data Concurrency Helper
        /// </summary>
        public ABDataConcurrencyHelper ConcurrencyHelper { get { return _concurrencyHelper; } }

        /// <summary>
        /// Check if Concurrency Helper is enabled
        /// </summary>
        protected bool isConcurrencyHelperEnabled = true;

        /// <summary>
        /// Check if Settings are enabled
        /// </summary>
        protected bool isSettingsEnabled = true;

        /// <summary>
        /// Settings client
        /// </summary>
        public ABSettingsClient SettingsClient { get { return _settingsClient; } }

        /// <summary>
        /// Logger
        /// </summary>
        protected ABAPIWebLogger WebLogger { get; private set; }

        /// <summary>
        /// Check if LoggerEvents is enabled
        /// </summary>
        protected bool isLoggerEventsEnabled = true;

        /// <summary>
        /// Event Logger for this form
        /// </summary>
        protected ABLoggerEvents LoggerEvents { get; private set; }

        /// <summary>
        /// Check if LoggerSQL is enabled
        /// </summary>
        protected bool isLoggerSQLEnabled = true;

        /// <summary>
        /// Event Logger for this form
        /// </summary>
        protected ABLoggerSQL LoggerSQL { get; private set; }

        /// <summary>
        /// Additional permissions to be used
        /// </summary>
        protected List<ABPermissionsClient.PermissionsSchema.Permission> customPermissionsSchema = new List<ABPermissionsClient.PermissionsSchema.Permission>();

        /// <summary>
        /// Additional settings to be used
        /// </summary>
        protected List<ABSettingsClient.SettingsSchema.Setting> customSettingsSchema = new List<ABSettingsClient.SettingsSchema.Setting>();

        /// <summary>
        /// Set this controller name
        /// </summary>
        protected string controllerName = null;

        /// <summary>
        /// Current auth token
        /// </summary>
        protected string authToken = null;

        /// <summary>
        /// Current user info
        /// </summary>
        protected ABAPIHFUserCache userData = null;

        /// <summary>
        /// Permissions all controllers
        /// </summary>
        private IDictionary<string, List<string>> _permissions = new Dictionary<string, List<string>>();

        /// <summary>
        /// Check if user is logged in
        /// </summary>
        private bool _isLogin = false;

        /// <summary>
        /// Permission client
        /// </summary>
        private ABPermissionsClient _permissionsClient = new ABPermissionsClient();

        /// <summary>
        /// Settings client
        /// </summary>
        private ABSettingsClient _settingsClient = new ABSettingsClient();

        /// <summary>
        /// Data Concurrency Helper
        /// </summary>
        private ABDataConcurrencyHelper _concurrencyHelper = new ABDataConcurrencyHelper();

        /// <summary>
        /// External injected objects
        /// </summary>
        private IDictionary<string, object> _injObjects = new Dictionary<string, object>();

        /// <summary>
        /// API agent
        /// </summary>
        private IABAPIAgent _apiAgent = null;

        /// <summary>
        /// API reponder
        /// </summary>
        private ABAPIResponder _apiResponder = null;

        public GenericController(IABAPIControllerInjector injector)
            : base()
        {
            //set user agent
            _apiAgent = injector.APIAgent;

            //get objects
            _injObjects = injector.InjObjects;

            //set controller name
            controllerName = this.GetType().Name;

            //initialize the logger
            WebLogger = new ABAPIWebLogger(injector.IsWebLoggerAccessEnabled, injector.IsWebLoggerErrorsEnabled, injector.IsWebLoggerExceptionsEnabled);

            Setup();

            //do not continue loading if caller as the following assembly type
            if (System.Reflection.Assembly.GetEntryAssembly() != null)
            {
                if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                    return;
            }

            //get authtoken
            var currentHttpContext = ABAPIWebApiConfig.HttpContextAccessor?.HttpContext;
            if (currentHttpContext != null)
                authToken = currentHttpContext.Request.Headers[ABAPIAgent.ContentHeaderTokenName];
            if (authToken == null)
            {
                if (_injObjects != null)
                {
                    if (_injObjects.ContainsKey(ABAPIAgent.ContentHeaderTokenName))
                        authToken = _injObjects[ABAPIAgent.ContentHeaderTokenName] as string;
                }
            }

            //get current user
            userData = _apiAgent.Get(_apiAgent.GetUsernameByToken(authToken));

            //get is login status
            _isLogin = _apiAgent.IsLogin(authToken);

            //load permissions
            if (injector.IsPermissionsEnabled)
            {
                if (_isLogin && userData != null && permissionsLevel == PermissionsLevel.Action)
                {
                    _permissionsClient = new ABPermissionsClient(injector.PermissionsConnectionString, userData.userinfo.UserId, injector.Application.GetName().Name);

                    //load permissions from user data
                    foreach (ABAPIHFUserCache.Permission.Module module in userData.permissions.modules)
                    {
                        List<string> permissions = new List<string>();
                        foreach (ABAPIHFUserCache.Permission.Module.Permission permission in module.permissions)
                            permissions.Add(permission.name);
                        _permissions.Add(module.name, permissions);
                    }
                }
            }
            else
            {
                permissionsLevel = PermissionsLevel.Disabled;
            }
            if (permissionsLevel == PermissionsLevel.Disabled)
                isPermissionsEnabled = false;
            else
                isPermissionsEnabled = true;

            //initialize settings
            if (injector.IsSettingsEnabled)
            {
                if (isSettingsEnabled)
                {
                    if (userData != null)
                    {
                        _settingsClient = new ABSettingsClient(injector.SettingsConnectionString, userData.userinfo.UserId, userData.userinfo.LogUsername, injector.Application.GetName().Name);
                    }
                    else
                    {
                        _settingsClient = new ABSettingsClient(injector.SettingsConnectionString, -1, ABAPIAgent.GuestUsername, injector.Application.GetName().Name);
                    }
                }
            }
            else
            {
                isSettingsEnabled = false;
            }

            //load concurrency helper
            if (injector.IsConcurrencyHelperEnabled)
            {
                if (isConcurrencyHelperEnabled)
                {
                    _concurrencyHelper = new ABDataConcurrencyHelper(injector.ConcurrencyHelperConnectionString);
                }
            }
            else
            {
                isConcurrencyHelperEnabled = false;
            }

            //initialize logger
            if (injector.IsLoggerEventsEnabled)
            {
                if (isLoggerEventsEnabled)
                {
                    LoggerEvents = new ABLoggerEvents(injector.LoggerEventsConnectionString, (userData != null ? userData.userinfo.LogUsername : ABAPIAgent.GuestUsername), injector.Application.GetName().Name, this.GetType().Name);
                }
            }
            else
            {
                isLoggerEventsEnabled = false;
            }
            if (injector.IsLoggerSQLEnabled)
            {
                if (isLoggerSQLEnabled)
                {
                    LoggerSQL = new ABLoggerSQL(injector.LoggerSQLConnectionString, (userData != null ? userData.userinfo.LogUsername : ABAPIAgent.GuestUsername), injector.Application.GetName().Name, this.GetType().Name);
                }
            }
            else
            {
                isLoggerSQLEnabled = false;
            }

            //set repsponder
            _apiResponder = new ABAPIResponder(WebLogger);
        }

        /// <summary>
        /// Override this method to setup the controller
        /// </summary>
        [NonAction]
        public virtual void Setup()
        { }

        /// <summary>
        /// Get the Permissions schema for the current controller
        /// </summary>
        /// <returns></returns>
        [NonAction]
        public IList<ABPermissionsClient.PermissionsSchema.Permission> GetPermissionsSchema()
        {
            IList<ABPermissionsClient.PermissionsSchema.Permission> ret = new List<ABPermissionsClient.PermissionsSchema.Permission>();

            if (permissionsLevel != PermissionsLevel.Disabled)
            {
                ret.Add(new ABPermissionsClient.PermissionsSchema.Permission(APIAgent.ApplicationName, this.GetType().Name, Permissions.View.ToString(), ""));
                ret.Add(new ABPermissionsClient.PermissionsSchema.Permission(APIAgent.ApplicationName, this.GetType().Name, Permissions.Update.ToString(), ""));
                foreach (ABPermissionsClient.PermissionsSchema.Permission permission in customPermissionsSchema)
                    ret.Add(permission);
            }

            return ret.ToList();
        }

        /// <summary>
        /// Get the Settings schema for the current controller
        /// </summary>
        /// <returns></returns>
        [NonAction]
        public IList<ABSettingsClient.SettingsSchema.Setting> GetSettingsSchema()
        {
            IList<ABSettingsClient.SettingsSchema.Setting> ret = new List<ABSettingsClient.SettingsSchema.Setting>();

            if (isSettingsEnabled)
            {
                foreach (ABSettingsClient.SettingsSchema.Setting setting in customSettingsSchema)
                    ret.Add(setting);
            }

            return ret.ToList();
        }

        /// <summary>
        /// Get all permissions for current user
        /// </summary>
        /// <param name="applicationName"></param>
        /// <returns></returns>
        [NonAction]
        public IList<ABPermissionsClient.PermissionsSchema.Permission> GetPermissions(string applicationName)
        {
            IList<ABPermissionsClient.PermissionsSchema.Permission> ret = new List<ABPermissionsClient.PermissionsSchema.Permission>();

            if (!IsLogin)
                return ret;

            if (!isPermissionsEnabled)
                return ret;

            //get applications to retrive
            string[] applications = new string[] { };
            if (String.IsNullOrEmpty(applicationName))
            {
                foreach (int applicationId in PermissionsClient.GetApplicationsId())
                {
                    string application = PermissionsClient.GetApplicationName(applicationId);
                    if (!String.IsNullOrEmpty(application))
                    {
                        applications = applications.Concat(new string[] { application }).ToArray();
                    }
                }
            }
            else
            {
                applications = applications.Concat(new string[] { applicationName }).ToArray();
            }


            //get permissions
            foreach (string application in applications)
            {
                Nullable<int> applicationId = PermissionsClient.GetApplicationId(application);
                if (applicationId != null)
                {
                    foreach (int moduleId in PermissionsClient.GetModulesId((int)applicationId))
                    {
                        string module = PermissionsClient.GetModuleName(moduleId);
                        if (!String.IsNullOrEmpty(module))
                        {
                            foreach (int permissionsId in PermissionsClient.GetPermissionsId((int)moduleId))
                            {
                                string permission = PermissionsClient.GetPermissionName(permissionsId);
                                if (!String.IsNullOrEmpty(permission))
                                {
                                    if (PermissionsClient.CheckPermission((int)permissionsId))
                                    {
                                        ret.Add(new ABPermissionsClient.PermissionsSchema.Permission(application, module, permission));
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return ret;
        }

        /// <summary>
        /// Check a permission for the current user
        /// </summary>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        [NonAction]
        public bool CheckPermission(string application, string module, string permission)
        {
            if (!IsLogin)
                return false;

            if (!isPermissionsEnabled)
                return true;

            if (String.IsNullOrEmpty(application))
                return false;
            if (String.IsNullOrEmpty(module))
                return false;
            if (String.IsNullOrEmpty(permission))
                return false;

            if (application == APIAgent.ApplicationName)
                return (_permissions.ContainsKey(module) ? (_permissions[module].Contains(permission) ? true : false) : false);
            else
            {
                bool checkpermission = false;
                Nullable<int> applicationId = PermissionsClient.GetApplicationId(application);
                if (applicationId != null)
                {
                    Nullable<int> moduleId = PermissionsClient.GetModuleId((int)applicationId, module);
                    if (moduleId != null)
                    {
                        Nullable<int> permissionsId = PermissionsClient.GetPermissionId((int)moduleId, permission);
                        if (permissionsId != null)
                        {
                            checkpermission = PermissionsClient.CheckPermission((int)permissionsId);
                        }
                    }
                }
                return checkpermission;
            }
        }

        /// <summary>
        /// Check a permission for the current user
        /// </summary>
        /// <param name="module"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        [NonAction]
        public bool CheckPermission(string module, string permission)
        {
            return CheckPermission(APIAgent.ApplicationName, module, permission);
        }

        /// <summary>
        /// Check a permission for the current user
        /// </summary>
        /// <param name="permission"></param>
        /// <returns></returns>
        [NonAction]
        public bool CheckPermission(string permission)
        {
            return CheckPermission(controllerName, permission);
        }

        /// <summary>
        /// Get all settings for current user
        /// </summary>
        /// <param name="applicationName"></param>
        /// <returns></returns>
        [NonAction]
        public IList<ABSettingsClient.SettingsSchema.Setting> GetSettings(string applicationName)
        {
            IList<ABSettingsClient.SettingsSchema.Setting> ret = new List<ABSettingsClient.SettingsSchema.Setting>();

            if (!isSettingsEnabled)
                return ret;

            //get applications to retrive
            string[] applications = new string[] { };
            if (String.IsNullOrEmpty(applicationName))
            {
                foreach (int applicationId in SettingsClient.GetApplicationsId())
                {
                    string application = SettingsClient.GetApplicationName(applicationId);
                    if (!String.IsNullOrEmpty(application))
                    {
                        applications = applications.Concat(new string[] { application }).ToArray();
                    }
                }
            }
            else
            {
                applications = applications.Concat(new string[] { applicationName }).ToArray();
            }

            //get settings
            foreach (string application in applications)
            {
                Nullable<int> applicationId = SettingsClient.GetApplicationId(application);
                if (applicationId != null)
                {
                    foreach (int moduleId in SettingsClient.GetModulesId((int)applicationId))
                    {
                        string module = SettingsClient.GetModuleName(moduleId);
                        if (!String.IsNullOrEmpty(module))
                        {
                            foreach (KeyValuePair<string, string> entry in SettingsClient.GetUserSettings((int)moduleId))
                            {
                                string setting = entry.Key;
                                string value = entry.Value;
                                if (!String.IsNullOrEmpty(setting))
                                {
                                    ret.Add(new ABSettingsClient.SettingsSchema.Setting(application, module, setting, null, value));
                                }
                            }
                        }
                    }
                }
            }

            return ret;
        }

        /// <summary>
        /// Get a setting value for the current user
        /// </summary>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="setting"></param>
        /// <returns></returns>
        [NonAction]
        public string GetSetting(string application, string module, string setting)
        {
            string ret = null;

            if (!isSettingsEnabled)
                return ret;

            if (String.IsNullOrEmpty(application))
                return ret;
            if (String.IsNullOrEmpty(module))
                return ret;
            if (String.IsNullOrEmpty(setting))
                return ret;

            Nullable<int> applicationId = SettingsClient.GetApplicationId(application);
            if (applicationId != null)
            {
                Nullable<int> moduleId = SettingsClient.GetModuleId((int)applicationId, module);
                if (moduleId != null)
                {
                    Nullable<int> settingId = SettingsClient.GetSettingId((int)moduleId, setting);
                    if (settingId != null)
                    {
                        ret = SettingsClient.GetSettingValue((int)settingId);
                    }
                }
            }

            return ret;
        }

        /// <summary>
        /// Get a setting value for the current user
        /// </summary>
        /// <param name="module"></param>
        /// <param name="setting"></param>
        /// <returns></returns>
        [NonAction]
        public string GetSetting(string module, string setting)
        {
            return GetSetting(APIAgent.ApplicationName, module, setting);
        }

        /// <summary>
        /// Get a setting value for the current user
        /// </summary>
        /// <param name="setting"></param>
        /// <returns></returns>
        [NonAction]
        public string GetSetting(string setting)
        {
            return GetSetting(controllerName, setting);
        }

        /// <summary>
        /// Set a setting value for the current user
        /// </summary>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="setting"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        [NonAction]
        public bool SetSetting(string application, string module, string setting, string value)
        {
            bool ret = false;

            if (!IsLogin)
                return ret;

            if (!isSettingsEnabled)
                return ret;

            Nullable<int> applicationId = SettingsClient.GetApplicationId(application);
            if (applicationId != null)
            {
                Nullable<int> moduleId = SettingsClient.GetModuleId((int)applicationId, module);
                if (moduleId != null)
                {
                    Nullable<int> settingId = SettingsClient.GetSettingId((int)moduleId, setting);
                    if (settingId != null)
                    {
                        ret = (SettingsClient.SetSettingValue((int)settingId, value) != -1);
                    }
                }
            }

            return ret;
        }

        /// <summary>
        /// Set a setting value for the current user
        /// </summary>
        /// <param name="module"></param>
        /// <param name="setting"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        [NonAction]
        public bool SetSetting(string module, string setting, string value)
        {
            return SetSetting(APIAgent.ApplicationName, module, setting, value);
        }

        /// <summary>
        /// Set a setting value for the current user
        /// </summary>
        /// <param name="setting"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        [NonAction]
        public bool SetSetting(string setting, string value)
        {
            return SetSetting(controllerName, setting, value);
        }
    }
}