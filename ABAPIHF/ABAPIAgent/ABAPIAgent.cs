#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Permissions;
using AB.UserLogin;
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
        /// Token secret key
        /// </summary>
        private readonly string _tokenSecret = "A6shsy/(810S)120lasd8=";

        /// <summary>
        /// Token audience
        /// </summary>
        private readonly string _tokenAudience = "ABAPIHF";

        /// <summary>
        /// Token issuer
        /// </summary>
        private readonly string _tokenIssuer = "ABAPIHF";

        /// <summary>
        /// Token expires days, default value
        /// </summary>
        private readonly Nullable<int> _tokenExpiresdays = 60;

        /// <summary>
        /// User cache expires days, default value
        /// </summary>
        private readonly Nullable<int> _usercacheExpiresdays = null;

        /// <summary>
        /// Calling application name
        /// </summary>
        private string _applicationName = null;

        /// <summary>
        /// Private apiToken handler
        /// </summary>
        private IABAPIToken _apiToken = null;

        /// <summary>
        /// Private userLogin
        /// </summary>
        IABUserLogin _userLogin = null;

        /// <summary>
        /// Permission connection string
        /// </summary>
        private readonly string _permissionsConnectionString = "";

        /// <summary>
        /// Hours to refresh the permissions for user
        /// </summary>
        private readonly Nullable<int> _permissionsRefreshhours = 60;

        /// <summary>
        /// Settings connection string
        /// </summary>
        private readonly string _settingsConnectionString = "";

        /// <summary>
        /// User login assembly path
        /// </summary>
        private readonly string _userLoginPath = "";

        /// <summary>
        /// User login arguments
        /// </summary>
        private readonly object[] _userLoginArgs = new object[] { };

#pragma warning disable
        public ABAPIAgent(
            Assembly application,
            string tokenSecret,
            string tokenAudience,
            Nullable<int> tokenExpiresdays,
            Nullable<int> usercacheExpiresdays,
            string apiAgentConnectionString,
            string permissionsConnectionString,
            Nullable<int> permissionsRefreshhours,
            string settingsConnectionString,
            string userLoginPath,
            object[] userLoginArgs)
        {
            this._tokenSecret = tokenSecret;
            this._tokenAudience = tokenAudience;
            this._tokenExpiresdays = tokenExpiresdays;
            this._usercacheExpiresdays = usercacheExpiresdays;
            this._permissionsConnectionString = permissionsConnectionString;
            this._permissionsRefreshhours = permissionsRefreshhours;
            this._settingsConnectionString = settingsConnectionString;
            this._userLoginPath = userLoginPath;
            this._userLoginArgs = userLoginArgs;

            if (application != null)
            {
                this._applicationAssembly = application;
                this._applicationName = _applicationAssembly.GetName().Name;

                _tokenIssuer = _applicationAssembly.GetName().Name;
            }

            //set apitoken hanlders
            _apiToken = new ABAPIJsonWebToken(_tokenSecret, _tokenIssuer, _tokenAudience, _tokenExpiresdays);

            //set userlogin
            try
            {
                userLoginPath = HttpContext.Current.Server.MapPath("~/" + this._userLoginPath);
            }
            catch
            { }
            _userLogin = ABUserLoginInstantiator.CreateUserLoginInstance(userLoginPath, userLoginArgs);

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
        }

        /// <summary>
        /// Perform a login
        /// </summary>
        /// <param name="request"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public string Login(string request, ref string[] errors)
        {
            string ret = null;

            errors = new string[] { };

            if (_userLogin != null)
            {
                //try login
                string[] errorst = new string[] { };
                if (_userLogin.Login(request, ref errorst))
                {
                    //remove previous cache document
                    try
                    {
                        _userCache.Remove(Query.EQ("username", _userLogin.Username));
                    }
                    catch { }

                    //add current cache
                    try
                    {
                        //get user permissions
                        ABAPIHFUser.Permission permissions = GetUserPermission(_userLogin.Id);

                        //build the cache document
                        ABAPIHFUser document = new ABAPIHFUser()
                        {
                            expirationdate = (_usercacheExpiresdays != null ? (Nullable<DateTime>)DateTime.UtcNow.AddDays((int)_usercacheExpiresdays) : null),
                            username = _userLogin.Username,
                            userinfo = new ABAPIHFUser.UserInfo()
                            {
                                UserId = _userLogin.Id,
                                Username = _userLogin.Username,
                                Displayname = _userLogin.Displayname,
                                LogUsername = _userLogin.LogUsername
                            },
                            permissions = permissions,
                            permissionsrefreshdate = (_permissionsRefreshhours != null ? (Nullable<DateTime>)DateTime.UtcNow.AddHours((int)_permissionsRefreshhours) : null)
                        };
                        Set(document);

                        //generate token 
                        ret = _apiToken.GetToken(_userLogin.Username, null);
                    }
                    catch { }
                }
                else
                {
                    if (errorst != null && errorst.Count() > 0)
                        errors = errors.Concat(errorst).ToArray();
                    else
                        errors = errors.Concat(new string[] { ABAPIAgentMessages.LoginErrorUnknown }).ToArray();
                }
            }
            else
            {
                errors = errors.Concat(new string[] { ABAPIAgentMessages.AuthInstanceError }).ToArray();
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
            bool ret = false;

            string username = null;
            bool isValidToken = _apiToken.ValidateToken(token, ref username);
            if (isValidToken)
            {
                ABAPIHFUser user = Get(username);
                ret = (user != null ? true : false);

                //try to rebuild permissions if needed
                if (user.permissionsrefreshdate != null)
                {
                    if ((DateTime)user.permissionsrefreshdate < DateTime.UtcNow)
                    {
                        UpdatePermissions(username);
                    }
                }
            }

            return ret;
        }

        /// <summary>
        /// Perform a logout
        /// </summary>
        /// <param name="username"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public bool Logout(string username, ref string[] errors)
        {
            bool ret = false;

            errors = new string[] { };

            if (_userCache == null)
                return ret;

            if (_userLogin != null && _userLogin.Username == username)
            {
                try
                {
                    //remove cache document
                    _userCache.Remove(Query.EQ("username", username));
                    ret = true;
                }
                catch
                {
                    errors = errors.Concat(new string[] { ABAPIAgentMessages.LogoutErrorToken }).ToArray();
                }
            }
            else
            {
                errors = errors.Concat(new string[] { ABAPIAgentMessages.NotLoggedIn }).ToArray();
            }

            return ret;
        }

        /// <summary>
        /// Refresh the login token
        /// </summary>
        /// <param name="token"></param>
        /// <param name="expiresdays"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public string RefreshLoginToken(string token, Nullable<int> expiresdays, ref string[] errors)
        {
            string ret = null;

            errors = new string[] { };

            string username = null;
            bool isValidToken = _apiToken.ValidateToken(token, ref username);
            if (isValidToken)
            {
                ABAPIHFUser document = Get(username);
                if (document != null && document.userinfo != null)
                    ret = _apiToken.GetToken(document.userinfo.Username, (expiresdays != null ? (Nullable<DateTime>)DateTime.UtcNow.AddDays((int)expiresdays).AddSeconds(1) : null));
            }
            else
            {
                errors = errors.Concat(new string[] { ABAPIAgentMessages.NotLoggedIn }).ToArray();
            }

            return ret;
        }

        /// <summary>
        /// Sign up
        /// </summary>
        /// <param name="request"></param>
        /// <param name="messages"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public bool SignUp(string request, ref string[] messages, ref string[] errors)
        {
            bool ret = false;

            messages = new string[] { };
            errors = new string[] { };

            if (_userCache == null)
                return ret;

            string[] errorst = new string[] { };

            if (_userLogin != null)
            {
                //try login
                if (_userLogin.CanSignUp)
                {
                    if (_userLogin.SignUp(request, ref messages, ref errorst))
                    {
                        ret = true;
                    }
                    else
                    {
                        if (errorst != null && errorst.Count() > 0)
                            errors = errors.Concat(errorst).ToArray();
                        else
                            errors = errors.Concat(new string[] { ABAPIAgentMessages.SignUpErrorUnknown }).ToArray();
                    }
                }
                else
                {
                    errors = errors.Concat(new string[] { ABAPIAgentMessages.SignUpCannot }).ToArray();
                }
            }
            else
            {
                errors = errors.Concat(new string[] { ABAPIAgentMessages.AuthInstanceError }).ToArray();
            }

            return ret;
        }

        /// <summary>
        /// Sign out
        /// </summary>
        /// <param name="request"></param>
        /// <param name="messages"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public bool SignOut(string request, ref string[] messages, ref string[] errors)
        {
            bool ret = false;

            messages = new string[] { };
            errors = new string[] { };

            if (_userCache == null)
                return ret;

            string[] errorst = new string[] { };

            if (_userLogin != null)
            {
                //try login
                if (_userLogin.CanSignOut)
                {
                    if (_userLogin.SignOut(request, ref messages, ref errorst))
                    {
                        _userLogin.Logout();

                        ret = true;
                    }
                    else
                    {
                        if (errorst != null && errorst.Count() > 0)
                            errors = errors.Concat(errorst).ToArray();
                        else
                            errors = errors.Concat(new string[] { ABAPIAgentMessages.SignOutErrorUnknown }).ToArray();
                    }
                }
                else
                {
                    errors = errors.Concat(new string[] { ABAPIAgentMessages.SignOutCannot }).ToArray();
                }
            }
            else
            {
                errors = errors.Concat(new string[] { ABAPIAgentMessages.AuthInstanceError }).ToArray();
            }

            return ret;
        }

        /// <summary>
        /// Restore a parameter
        /// </summary>
        /// <param name="request"></param>
        /// <param name="messages"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public bool RestoreParameter(string request, ref string[] messages, ref string[] errors)
        {
            bool ret = false;

            messages = new string[] { };
            errors = new string[] { };

            if (_userCache == null)
                return ret;

            string[] errorst = new string[] { };

            if (_userLogin != null)
            {
                //try login
                if (_userLogin.CanRestoreParameter(request))
                {
                    if (_userLogin.RestoreParameter(request, ref messages, ref errorst))
                    {
                        ret = true;
                    }
                    else
                    {
                        if (errorst != null && errorst.Count() > 0)
                            errors = errors.Concat(errorst).ToArray();
                        else
                            errors = errors.Concat(new string[] { ABAPIAgentMessages.RestoreParameterErrorUnknown }).ToArray();
                    }
                }
                else
                {
                    errors = errors.Concat(new string[] { ABAPIAgentMessages.RestoreParameterCannot }).ToArray();
                }
            }
            else
            {
                errors = errors.Concat(new string[] { ABAPIAgentMessages.AuthInstanceError }).ToArray();
            }

            return ret;
        }

        /// <summary>
        /// Change a parameter
        /// </summary>
        /// <param name="request"></param>
        /// <param name="messages"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public bool ChangeParameter(string request, ref string[] messages, ref string[] errors)
        {
            bool ret = false;

            messages = new string[] { };
            errors = new string[] { };

            if (_userCache == null)
                return ret;

            string[] errorst = new string[] { };

            if (_userLogin != null)
            {
                //try login
                if (_userLogin.CanChangeParameter(request))
                {
                    if (_userLogin.ChangeParameter(request, ref messages, ref errorst))
                    {
                        ret = true;
                    }
                    else
                    {
                        if (errorst != null && errorst.Count() > 0)
                            errors = errors.Concat(errorst).ToArray();
                        else
                            errors = errors.Concat(new string[] { ABAPIAgentMessages.ChangeParameterErrorUnknown }).ToArray();
                    }
                }
                else
                {
                    errors = errors.Concat(new string[] { ABAPIAgentMessages.ChangeParameterCannot }).ToArray();
                }
            }
            else
            {
                errors = errors.Concat(new string[] { ABAPIAgentMessages.AuthInstanceError }).ToArray();
            }

            return ret;
        }

        /// <summary>
        /// Get a user entry
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public ABAPIHFUser Get(string username)
        {
            ABAPIHFUser ret = null;

            if (_userCache == null)
                return ret;

            if (username == null)
                return ret;
            if (username.Trim().CompareTo("") == 0)
                return ret;

            try
            {
                //get cache document
                ret = _userCache.FindOne(Query.EQ("username", username));
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Get the username by token
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public string GetUsernameByToken(string token)
        {
            string username = null;
            bool isValidToken = _apiToken.ValidateToken(token, ref username);
            return (isValidToken ? username : null);
        }

        /// <summary>
        /// Load the userid by token
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public Nullable<int> LoadUserId(string token)
        {
            Nullable<int> ret = null;
            string username = null;
            bool isValidToken = _apiToken.ValidateToken(token, ref username);
            if (isValidToken)
            {
                ABAPIHFUser user = Get(username);
                if (user != null)
                {
                    if (user.userinfo != null)
                    {
                        ret = user.userinfo.UserId;
                    }
                }
            }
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
                //set cache document
                _userCache.Save(document);
                ret = true;
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Purge older user entry
        /// </summary>
        public bool Purge()
        {
            bool ret = false;

            if (_userCache == null)
                return ret;

            try
            {
                //purge old cache document
                _userCache.Remove(Query.And(
                    Query.LT("expirationdate", DateTime.UtcNow)
                    ));
                ret = true;
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Get all user permissions
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        private ABAPIHFUser.Permission GetUserPermission(int userId)
        {
            ABAPIHFUser.Permission ret = new ABAPIHFUser.Permission();

            //get all user permissions
            if (ApplicationAssembly != null)
            {
                ret.modules = new List<ABAPIHFUser.Permission.Module>();
                if (!String.IsNullOrEmpty(_permissionsConnectionString))
                {
                    ABPermissionsClient permissionsClient = new ABPermissionsClient(_permissionsConnectionString);
                    foreach (Type t in ApplicationAssembly.GetTypes().Where(t => typeof(GenericController).IsAssignableFrom(t)))
                    {
                        //get module permission
                        ABAPIHFUser.Permission.Module permissionModule = new ABAPIHFUser.Permission.Module();
                        string moduleName = t.Name;
                        permissionModule.name = moduleName;
                        permissionModule.permissions = new List<ABAPIHFUser.Permission.Module.Permission>();

                        //load permissions
                        foreach (string permissionName in permissionsClient.GetUserPermissions(userId, ApplicationName, moduleName).ToList())
                        {
                            permissionModule.permissions.Add(new ABAPIHFUser.Permission.Module.Permission()
                            {
                                name = permissionName
                            });
                        }

                        //add module permission
                        ret.modules.Add(permissionModule);
                    }
                }
            }

            return ret;
        }

        /// <summary>
        /// Update the user cache permissions
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public bool UpdatePermissions(string username)
        {
            bool ret = false;

            if (_userCache == null)
                return ret;

            ABAPIHFUser document = Get(username);
            if (document != null && document.userinfo != null)
            {
                ABAPIHFUser.Permission permissions = GetUserPermission(document.userinfo.UserId);
                document.permissions = permissions;
                document.permissionsrefreshdate = (_permissionsRefreshhours != null ? (Nullable<DateTime>)DateTime.UtcNow.AddHours((int)_permissionsRefreshhours) : null);

                try
                {
                    _userCache.Update(
                        Query.EQ("username", username),
                        Update.Replace(document),
                        UpdateFlags.Upsert);
                    ret = true;
                }
                catch { }
            }

            return ret;
        }
    }
}
