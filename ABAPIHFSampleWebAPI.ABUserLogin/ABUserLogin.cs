#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Linq;
#if NETFRAMEWORK
using System.Web.Script.Serialization;
#else
using System.Text.Json;
#endif

namespace AB.UserLogin
{
    public class ABUserLogin : IABUserLogin
    {

        #region IABUserLogin Members

        public int Id
        {
            get;
            protected set;
        }

        public string Username
        {
            get;
            protected set;
        }

        public string Displayname
        {
            get;
            protected set;
        }

        public string LogUsername
        {
            get;
            protected set;
        }

        public bool CanLogin
        {
            get
            {
                return true;
            }
        }

        public bool Login(string request, ref string[] errors)
        {
            bool ret = false;

            errors = new string[] { };

            LoginParams loginParams = null;
            try
            {
                loginParams = Deserialize<LoginParams>(request);
            }
            catch
            {
                errors = errors.Concat(new string[] { "Invalid request." }).ToArray();
                return ret;
            }

            if (loginParams.username == TestUsername && loginParams.password == TestPassword)
            {
                Id = -1;
                Username = TestUsername;
                Displayname = TestUsername;
                LogUsername = TestUsername;
                IsLogin = true;

                ret = true;
            }
            else
            {
                errors = errors.Concat(new string[] { "Can not login." }).ToArray();
            }

            if (!IsLogin)
            {
                LogoutUser();
                ret = false;
            }

            return ret;
        }

        public bool IsLogin
        {
            get;
            protected set;
        }

        public bool CanLogout
        {
            get
            {
                return true;
            }
        }

        public bool Logout()
        {
            return LogoutUser();
        }

        public bool IsLogout
        {
            get
            {
                return !IsLogin;
            }
        }

        public bool CanSignUp
        {
            get { return true; }
        }

        public bool SignUp(string request, ref string[] messages, ref string[] errors)
        {
            bool ret = false;

            messages = new string[] { };
            errors = new string[] { };

            SignUpParams signUpParams = null;
            try
            {
                signUpParams = Deserialize<SignUpParams>(request);
            }
            catch
            {
                errors = errors.Concat(new string[] { "Invalid request." }).ToArray();
                return ret;
            }

            if (signUpParams.username == TestUsername && signUpParams.password == TestPassword)
            {
                messages = messages.Concat(new string[] { "Ok" }).ToArray();
                ret = true;
            }
            else
            {
                errors = errors.Concat(new string[] { "Can not signup." }).ToArray();
            }

            return ret;
        }

        public bool CanSignOut
        {
            get { return true; }
        }

        public bool SignOut(string request, ref string[] messages, ref string[] errors)
        {
            bool ret = false;

            messages = new string[] { };
            errors = new string[] { };

            SignOutParams signOutParams = null;
            try
            {
                signOutParams = Deserialize<SignOutParams>(request);
            }
            catch
            {
                errors = errors.Concat(new string[] { "Invalid request." }).ToArray();
                return ret;
            }

            if (signOutParams.username == TestUsername && signOutParams.password == TestPassword)
            {
                messages = messages.Concat(new string[] { "Ok" }).ToArray();
                ret = true;
            }
            else
            {
                errors = errors.Concat(new string[] { "Can not signup." }).ToArray();
            }

            return ret;
        }

        public bool CanChangeParameter(string request)
        {
            ChangeParameterParams changeParameterParams = null;
            try
            {
                changeParameterParams = Deserialize<ChangeParameterParams>(request);
            }
            catch
            { }

            if (changeParameterParams != null)
            {
                if (changeParameterParams.parameterKey == "password")
                    return true;
            }

            return false;

        }

        public bool ChangeParameter(string request, ref string[] messages, ref string[] errors)
        {
            bool ret = false;

            messages = new string[] { };
            errors = new string[] { };

            ChangeParameterParams changeParameterParams = null;
            try
            {
                changeParameterParams = Deserialize<ChangeParameterParams>(request);
            }
            catch
            {
                errors = errors.Concat(new string[] { "Invalid request." }).ToArray();
                return ret;
            }

            if (changeParameterParams.parameterKey.Trim() == "password")
            {
                if (!IsLogin)
                {
                    errors = errors.Concat(new string[] { "Must be login to change the password." }).ToArray();
                }
                else
                {
                    messages = messages.Concat(new string[] { "Ok" }).ToArray();
                    ret = true;
                }
            }

            return ret;
        }

        public bool CanRestoreParameter(string request)
        {
            RestoreParameterParams restoreParameterParams = null;
            try
            {
                restoreParameterParams = Deserialize<RestoreParameterParams>(request);
            }
            catch
            { }

            if (restoreParameterParams != null)
            {
                if (restoreParameterParams.parameterKey == "password")
                    return true;
            }

            return false;
        }

        public bool RestoreParameter(string request, ref string[] messages, ref string[] errors)
        {
            bool ret = false;

            messages = new string[] { };
            errors = new string[] { };

            RestoreParameterParams restoreParameterParams = null;
            try
            {
                restoreParameterParams = Deserialize<RestoreParameterParams>(request);
            }
            catch
            {
                errors = errors.Concat(new string[] { "Invalid request." }).ToArray();
                return ret;
            }

            if (restoreParameterParams.parameterKey.Trim() == "password")
            {
                if (IsLogin)
                {
                    errors = errors.Concat(new string[] { "Login user can not request a new password." }).ToArray();
                }
                else
                {
                    messages = messages.Concat(new string[] { "Ok" }).ToArray();
                    ret = true;
                }
            }

            return ret;
        }

        public void ShowUserInfoForm()
        { }

        public bool IsPermissionsEnabled
        {
            get { return true; }
        }

        #endregion

        /// <summary>
        /// Login parameters
        /// </summary>
        public class LoginParams
        {
            public string username { get; set; } = "";
            public string password { get; set; } = "";
        }

        /// <summary>
        /// ChangeParameter parameters
        /// </summary>
        public class ChangeParameterParams
        {
            public string parameterKey { get; set; } = "";
            public string password { get; set; } = "";
        }

        /// <summary>
        /// RestoreParameter parameters
        /// </summary>
        public class RestoreParameterParams
        {
            public string parameterKey { get; set; } = "";
            public string password { get; set; } = "";
        }

        /// <summary>
        /// SignUp parameters
        /// </summary>
        public class SignUpParams
        {
            public string username { get; set; } = "";
            public string password { get; set; } = "";
        }

        /// <summary>
        /// SignOut parameters
        /// </summary>
        public class SignOutParams
        {
            public string username { get; set; } = "";
            public string password { get; set; } = "";
        }

        public const string TestUsername = "testuser";
        public const string TestPassword = "123456";

        private static T DeserializeRequest<T>(string request)
        {
#if NETFRAMEWORK
            return new JavaScriptSerializer().Deserialize<T>(request);
#else
            return System.Text.Json.JsonSerializer.Deserialize<T>(request);
#endif
        }

        /// <summary>
        /// Userlogin costructor
        /// </summary>
        /// <param name="args"></param>
        public ABUserLogin(params object[] args)
        { }

        /// <summary>
        /// Perform a logout
        /// </summary>
        /// <returns></returns>
        private bool LogoutUser()
        {
            Id = -1;
            Username = null;
            Displayname = null;
            LogUsername = null;
            IsLogin = false;

            return true;
        }

        private static T Deserialize<T>(string request)
        {
#if NETFRAMEWORK
            return new JavaScriptSerializer().Deserialize<T>(request);
#else
            return JsonSerializer.Deserialize<T>(request, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
#endif
        }
    }

}
