#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Permissions;
using AB.UserLogin;
using MongoDB.Driver;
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
        /// Data model
        /// </summary>
        private IABAPIHFModel _model = null;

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

        public ABAPIAgent(
            Assembly application,
            string tokenSecret,
            string tokenAudience,
            Nullable<int> tokenExpiresdays,
            Nullable<int> usercacheExpiresdays,
            string apiModelConnectionString,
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
                userLoginPath = this._userLoginPath;
                if (HttpContext.Current != null)
                    userLoginPath = HttpContext.Current.Server.MapPath("~/" + this._userLoginPath);
            }
            catch
            { }
            _userLogin = ABUserLoginInstantiator.CreateUserLoginInstance(userLoginPath, userLoginArgs);

            _model = new ABAPIHFModelMongo(apiModelConnectionString);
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
                    _model.UserCache.Remove(_userLogin.Username);

                    //add current cache
                    try
                    {
                        //get user permissions
                        ABAPIHFUserCache.Permission permissions = GetUserPermission(_userLogin.Id);

                        //build the cache document
                        ABAPIHFUserCache document = new ABAPIHFUserCache()
                        {
                            expirationdate = (_usercacheExpiresdays != null ? (Nullable<DateTime>)DateTime.UtcNow.AddDays((int)_usercacheExpiresdays) : null),
                            username = _userLogin.Username,
                            userinfo = new ABAPIHFUserCache.UserInfo()
                            {
                                UserId = _userLogin.Id,
                                Username = _userLogin.Username,
                                Displayname = _userLogin.Displayname,
                                LogUsername = _userLogin.LogUsername
                            },
                            permissions = permissions,
                            permissionsrefreshdate = (_permissionsRefreshhours != null ? (Nullable<DateTime>)DateTime.UtcNow.AddHours((int)_permissionsRefreshhours) : null)
                        };
                        _model.UserCache.Add(document);

                        //generate token 
                        ret = _apiToken.GetToken(_userLogin.Username, _userLogin.Displayname, null);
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
                errors = errors.Concat(new string[] { ABAPIAgentMessages.AuthInstanceError
    }).ToArray();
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
                ABAPIHFUserCache document = _model.UserCache.Find(username);
                ret = (document != null ? true : false);

                //try to rebuild permissions if needed
                if (document != null && document.permissionsrefreshdate != null)
                {
                    if ((DateTime)document.permissionsrefreshdate < DateTime.UtcNow)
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

            if (_userLogin != null && _userLogin.Username == username)
            {
                //try to remove user cache only if expires days is set
                if (this._usercacheExpiresdays != null)
                {
                    if (!_model.UserCache.Remove(username))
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
                ABAPIHFUserCache document = _model.UserCache.Find(username);
                if (document != null && document.userinfo != null)
                    ret = _apiToken.GetToken(document.userinfo.Username, document.userinfo.Displayname, (expiresdays != null ? (Nullable<DateTime>)DateTime.UtcNow.AddDays((int)expiresdays).AddSeconds(1) : null));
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

            string[] errorst = new string[] { };

            if (_userLogin != null)
            {
                //try login
                if (_userLogin.CanSignOut)
                {
                    if (_userLogin.SignOut(request, ref messages, ref errorst))
                    {
                        //remove cache document
                        if (!String.IsNullOrEmpty(_userLogin.Username))
                            _model.UserCache.Remove(_userLogin.Username);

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

            string[] errorst = new string[] { };

            if (_userLogin != null)
            {
                //check paramenter change login
                if (_userLogin.CanChangeParameter(request))
                {
                    if (_userLogin.ChangeParameter(request, ref messages, ref errorst))
                    {
                        //remove cache document
                        if (!String.IsNullOrEmpty(_userLogin.Username))
                            _model.UserCache.Remove(_userLogin.Username);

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
                ABAPIHFUserCache document = _model.UserCache.Find(username);
                if (document != null && document.userinfo != null)
                    ret = document.userinfo.UserId;
            }
            return ret;
        }

        /// <summary>
        /// Get a user entry
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public ABAPIHFUserCache Get(string username)
        {
            return _model.UserCache.Find(username);
        }

        /// <summary>
        /// Get all user permissions
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        private ABAPIHFUserCache.Permission GetUserPermission(int userId)
        {
            ABAPIHFUserCache.Permission ret = new ABAPIHFUserCache.Permission();

            //get all user permissions
            if (ApplicationAssembly != null)
            {
                ret.modules = new List<ABAPIHFUserCache.Permission.Module>();
                if (!String.IsNullOrEmpty(_permissionsConnectionString))
                {
                    ABPermissionsClient permissionsClient = new ABPermissionsClient(_permissionsConnectionString);
                    foreach (Type t in ApplicationAssembly.GetTypes().Where(t => typeof(GenericController).IsAssignableFrom(t)))
                    {
                        //get module permission
                        ABAPIHFUserCache.Permission.Module permissionModule = new ABAPIHFUserCache.Permission.Module();
                        string moduleName = t.Name;
                        permissionModule.name = moduleName;
                        permissionModule.permissions = new List<ABAPIHFUserCache.Permission.Module.Permission>();

                        //load permissions
                        foreach (string permissionName in permissionsClient.GetUserPermissions(userId, ApplicationName, moduleName).ToList())
                        {
                            permissionModule.permissions.Add(new ABAPIHFUserCache.Permission.Module.Permission()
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

            ABAPIHFUserCache document = _model.UserCache.Find(username);
            if (document != null && document.userinfo != null)
            {
                ABAPIHFUserCache.Permission permissions = GetUserPermission(document.userinfo.UserId);
                document.permissions = permissions;
                document.permissionsrefreshdate = (_permissionsRefreshhours != null ? (Nullable<DateTime>)DateTime.UtcNow.AddHours((int)_permissionsRefreshhours) : null);

                ret = _model.UserCache.Upsert(username, document);
            }

            return ret;
        }
    }
}
