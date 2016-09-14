#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Permissions;
using AB.UserLogin;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;

namespace AB.API.HF
{
    public class ABAPIAgent : IABAPIAgent
    {
        /// <summary>
        /// Calling application
        /// </summary>
        public Assembly ApplicationAssembly { get { return _applicationAssembly; } }

        /// <summary>
        /// Calling application name
        /// </summary>
        public string ApplicationName { get { return _applicationName; } }

        /// <summary>
        /// Default Mongo collection name
        /// </summary>
        public const string UserCacheCollectionName = "che_usercache";

        /// <summary>
        /// Mongo collection for the usercache
        /// </summary>
        private MongoCollection<ABAPIHFUser> _userCache = null;

        /// <summary>
        /// Get or Set expiration days for log
        /// </summary>
        public Nullable<int> ExpirationDays { get; set; }

        /// <summary>
        /// Default expiration days
        /// </summary>
        public const int DefaultExpirationDays = 180;

        /// <summary>
        /// Header content authorization token name
        /// </summary>
        public const string ContentHeaderTokenName = "AuthToken";

        /// <summary>
        /// The not logged in username
        /// </summary>
        public const string GuestUsername = "guest";

        /// <summary>
        /// Calling application
        /// </summary>
        private Assembly _applicationAssembly = null;

        /// <summary>
        /// Calling application name
        /// </summary>
        private string _applicationName = null;

        private readonly string _permissionsConnectionString = "";
        private readonly string _settingsConnectionString = "";
        private readonly string _userLoginPath = "";
        private readonly object[] _userLoginArgs = new object[] { };

#pragma warning disable
        public ABAPIAgent(
            Assembly application,
            string apiAgentConnectionString,
            string permissionsConnectionString,
            string settingsConnectionString,
            string userLoginPath,
            object[] userLoginArgs)
        {
            this._permissionsConnectionString = permissionsConnectionString;
            this._settingsConnectionString = settingsConnectionString;
            this._userLoginPath = userLoginPath;
            this._userLoginArgs = userLoginArgs;

            if (application != null)
            {
                this._applicationAssembly = application;
                this._applicationName = _applicationAssembly.GetName().Name;
            }

            try
            {
                MongoServer loggersql_server = (new MongoClient(apiAgentConnectionString)).GetServer();
                MongoDatabase loggersql_database = loggersql_server.GetDatabase(MongoUrl.Create(apiAgentConnectionString).DatabaseName);
                _userCache = loggersql_database.GetCollection<ABAPIHFUser>(UserCacheCollectionName);
                //create indexes
                if (!_userCache.IndexExists("userid"))
                    _userCache.CreateIndex("userid");
                if (!_userCache.IndexExists("expirationdate"))
                    _userCache.CreateIndex("expirationdate");
            }
            catch { }

            //set default values
            ExpirationDays = DefaultExpirationDays;
        }

        /// <summary>
        /// Perform a login
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public string Login(string username, string password, ref string[] errors)
        {
            string ret = null;

            errors = new string[] { };

            //create userlogin
            string userLoginPath = HttpContext.Current.Server.MapPath("~/" + this._userLoginPath);
            object[] userLoginArgs = new object[] { };
            IABUserLogin userLogin = ABUserLoginInstantiator.CreateUserLoginInstance(userLoginPath, userLoginArgs);

            //try login
            userLogin.Login(ref errors, new object[] { username, password });
            if (userLogin.IsLogin)
            {
                //do logout previous tokens
                try
                {
                    _userCache.Remove(Query.EQ("userid", userLogin.Id));
                }
                catch { }

                ABAPIHFUser.Permission permissions = new ABAPIHFUser.Permission();
                //get all user permissions
                if (ApplicationAssembly != null)
                {
                    permissions.modules = new List<ABAPIHFUser.Permission.Module>();
                    ABPermissionsClient permissionsClient = new ABPermissionsClient(_permissionsConnectionString);
                    foreach (Type t in ApplicationAssembly.GetTypes().Where(t => typeof(GenericController).IsAssignableFrom(t)))
                    {
                        //get module permission
                        ABAPIHFUser.Permission.Module permissionModule = new ABAPIHFUser.Permission.Module();
                        string moduleName = t.Name;
                        permissionModule.name = moduleName;
                        permissionModule.permissions = new List<ABAPIHFUser.Permission.Module.Permission>();

                        //load permissions
                        foreach (string permissionName in permissionsClient.GetUserPermissions(userLogin.Id, ApplicationName, moduleName).ToList())
                        {
                            permissionModule.permissions.Add(new ABAPIHFUser.Permission.Module.Permission()
                            {
                                name = permissionName
                            });
                        }

                        //add module permission
                        permissions.modules.Add(permissionModule);
                    }
                }
                try
                {
                    //add cache document
                    ABAPIHFUser document = new ABAPIHFUser()
                    {
                        expirationdate = DateTime.Now.AddDays((int)ExpirationDays),
                        userid = userLogin.Id,
                        userinfo = new ABAPIHFUser.UserInfo()
                        {
                            UserId = userLogin.Id,
                            Username = userLogin.Username,
                            Displayname = userLogin.Displayname,
                            LogUsername = userLogin.LogUsername
                        },
                        permissions = permissions
                    };
                    Set(document);

                    ret = document._id.ToString();
                }
                catch { }
            }

            return ret;
        }

        /// <summary>
        /// Check if any token exists
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public bool IsLogin(string token)
        {
            return (Get(token) != null ? true : false);
        }

        /// <summary>
        /// Perform a logout
        /// </summary>
        /// <param name="token"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public bool Logout(string token, ref string[] errors)
        {
            bool ret = false;

            errors = new string[] { };

            if (_userCache == null)
                return ret;

            if (token == null)
                return ret;
            if (token.Trim().CompareTo("") == 0)
                return ret;

            try
            {
                _userCache.Remove(Query.EQ("_id", new ObjectId(token)));
                ret = true;
            }
            catch
            {
                errors = errors.Concat(new string[] { "Exception happened removing token." }).ToArray();
            }

            return ret;
        }

        /// <summary>
        /// Get a user entry
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public ABAPIHFUser Get(string token)
        {
            ABAPIHFUser ret = null;

            if (_userCache == null)
                return ret;

            if (token == null)
                return ret;
            if (token.Trim().CompareTo("") == 0)
                return ret;

            try
            {
                ret = _userCache.FindOne(Query.EQ("_id", new ObjectId(token)));
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Set a user entry
        /// </summary>
        /// <param name="document"></param>
        /// <returns></returns>
        private bool Set(ABAPIHFUser document)
        {
            bool ret = false;

            if (_userCache == null)
                return ret;

            if (document == null)
                return ret;

            try
            {
                _userCache.Save(document);
                ret = true;
            }
            catch { }

            return ret;
        }


        public bool UpdatePermissions(string token, int userId, string application)
        {
            bool ret = false;

            if (_userCache == null)
                return ret;

            if (token == null)
                return ret;
            if (token.Trim().CompareTo("") == 0)
                return ret;

            return ret;
        }
        /*
        public void UpdateSettings(string token, int userId, string application)
        {
            ABSettingsClient settingsClient = new ABSettingsClient(_settingsConnectionString, userId, application);
        }

        internal void SetUserInfo(ABAPIHFUserInfo userInfo)
        {
            this.UserInfo = userInfo;
        }

        internal void SetPermissionsSchema(ABPermissionsClient.PermissionsSchema permissionsSchema)
        {
            this.PermissionsSchema = permissionsSchema;
        }

        internal void SetSettingsSchema(ABSettingsClient.SettingsSchema settingsSchema)
        {
            this.SettingsSchema = settingsSchema;
        }
        */

    }
}