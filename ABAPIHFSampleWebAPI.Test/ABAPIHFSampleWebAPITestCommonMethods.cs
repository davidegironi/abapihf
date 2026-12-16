using AB.API.HF;
using AB.API.HF.Controllers;
using AB.APIHFSample.WebAPI.Controllers;
using AB.ModelMini.Settings;
using AB.ModelMini.Settings.Model.Entity;
using AB.ModelMini.UGP;
using AB.ModelMini.UGP.Model.Entity;
using NUnit.Framework;
using System.Linq;
using System.Net.Http;
using System.Web.Script.Serialization;

namespace AB.APIHFSample.WebAPI.Test
{
    [TestFixture]
    public partial class ABAPIHFSampleWebAPITest
    {
        private string _loginToken = null;

        private ABModelMiniUGP _modelminiUGP = null;
        private ABModelMiniSettings _modelminiSettings = null;

        private int _userid = 1; //fake user id
        private string _application = "ABAPIHFSampleWebAPI";
        private string _applicationtest = "ABAPIHFSampleWebAPI2";
        private string _applicationModule1 = "Test_ABAPIHFSampleWebAPIM1";
        private string _applicationtestModule1 = "Test_ABAPIHFSampleWebAPI2M1";
        private string _applicationModule1Setting1 = "Test_ABAPIHFSampleWebAPIM1S1";
        private string _applicationtestModule1Setting1 = "Test_ABAPIHFSampleWebAPI2M1S1";
        private string _applicationModule1Permission1 = "Test_ABAPIHFSampleWebAPIM1P1";
        private string _applicationtestModule1Permission1 = "Test_ABAPIHFSampleWebAPI2M1P1";
        private string _applicationModule2 = "TestABPermissionsController";
        private string _applicationModule2Permission1 = "permissionx";
        private string _applicationModule3 = "ABPermissionsController";
        private string _applicationModule3Permission1 = ABAPIPermissionsController.CustomPermissions.ViewAllApplication.ToString();
        private string _applicationModule4 = "Table1Controller";
        private string _applicationModule4Permission1 = GenericController.Permissions.View.ToString();
        private string _applicationModule4Permission2 = GenericController.Permissions.Update.ToString();

        /// <summary>
        /// Do a login
        /// </summary>
        /// <returns></returns>
        public string Login()
        {
            string ret = null;

            HttpResponseMessage response = null;
            ABAuthController controller = null;

            controller = new ABAuthController(_injector);
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), null);
            ret = new JavaScriptSerializer().Deserialize<ABAPIAuthController.PostResponse>(response.Content.ReadAsStringAsync().Result).token;

            //set injector
            _loginToken = ret;
            if (_injector.InjObjects.ContainsKey(ABAPIAgent.ContentHeaderTokenName))
                _injector.InjObjects[ABAPIAgent.ContentHeaderTokenName] = _loginToken;
            else
                _injector.InjObjects.Add(ABAPIAgent.ContentHeaderTokenName, _loginToken);

            return ret;
        }

        /// <summary>
        /// Do a logout
        /// </summary>
        /// <returns></returns>
        public string Logout()
        {
            string ret = null;

            HttpResponseMessage response = null;
            ABAuthController controller = null;

            controller = new ABAuthController(_injector);
            response = controller.Delete(ABAPIHttpHelper.BuildHttpRequestMessage());
            ret = new JavaScriptSerializer().Deserialize<ABAPIAuthController.PostResponse>(response.Content.ReadAsStringAsync().Result).token;

            _loginToken = null;

            return ret;
        }

        /// <summary>
        /// Do a login
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public string LoginSample(string username, string password)
        {
            string ret = null;

            HttpResponseMessage response = null;
            ABAuthController controller = null;

            controller = new ABAuthController(_injector);
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new JavaScriptSerializer().Serialize(new
            {
                username = username,
                password = password
            }));
            ret = new JavaScriptSerializer().Deserialize<ABAPIAuthController.PostResponse>(response.Content.ReadAsStringAsync().Result).token;

            //set injector
            _loginToken = ret;
            if (_injector.InjObjects.ContainsKey(ABAPIAgent.ContentHeaderTokenName))
                _injector.InjObjects[ABAPIAgent.ContentHeaderTokenName] = _loginToken;
            else
                _injector.InjObjects.Add(ABAPIAgent.ContentHeaderTokenName, _loginToken);

            return ret;
        }

        /// <summary>
        /// Do a logout
        /// </summary>
        /// <returns></returns>
        public string LogoutSample()
        {
            string ret = null;

            HttpResponseMessage response = null;
            ABAuthController controller = null;

            controller = new ABAuthController(_injector);
            response = controller.Delete(ABAPIHttpHelper.BuildHttpRequestMessage());
            ret = new JavaScriptSerializer().Deserialize<ABAPIAuthController.PostResponse>(response.Content.ReadAsStringAsync().Result).token;

            _loginToken = null;

            return ret;
        }

        /// <summary>
        /// Add the login header token
        /// </summary>
        public void AddLoginToken(ref HttpRequestMessage request)
        {
            request.Headers.Add(ABAPIAgent.ContentHeaderTokenName, _loginToken);
        }

        /// <summary>
        /// Add permissions
        /// </summary>
        public void PermissionsAdd(bool addViewAllApplication)
        {
            //add permissions
            ugp_applications application = new ugp_applications()
            {
                applications_name = _application
            };
            _modelminiUGP.Applications.Add(application);
            ugp_applications applicationtest = new ugp_applications()
            {
                applications_name = _applicationtest
            };
            _modelminiUGP.Applications.Add(applicationtest);
            ugp_modules applicationModule1 = new ugp_modules()
            {
                applications_id = application.applications_id,
                modules_name = _applicationModule1
            };
            _modelminiUGP.Modules.Add(applicationModule1);
            ugp_modules applicationtestModule1 = new ugp_modules()
            {
                applications_id = applicationtest.applications_id,
                modules_name = _applicationtestModule1
            };
            _modelminiUGP.Modules.Add(applicationtestModule1);
            ugp_modules applicationModule2 = new ugp_modules()
            {
                applications_id = application.applications_id,
                modules_name = _applicationModule2
            };
            _modelminiUGP.Modules.Add(applicationModule2);
            _modelminiUGP.Permissions.Add(new ugp_permissions()
            {
                modules_id = applicationModule1.modules_id,
                permissions_name = _applicationModule1Permission1
            });
            ugp_permissions applicationtestModule1Permission1 = new ugp_permissions()
            {
                modules_id = applicationtestModule1.modules_id,
                permissions_name = _applicationtestModule1Permission1
            };
            _modelminiUGP.Permissions.Add(applicationtestModule1Permission1);
            _modelminiUGP.PermissionsMembers.Add(new ugp_permissionsmembers()
            {
                permissions_id = applicationtestModule1Permission1.permissions_id,
                permissionsmembers_allowdeny = 1,
                users_id = null,
                groups_id = null
            });
            ugp_permissions applicationModule2Permission1 = new ugp_permissions()
            {
                modules_id = applicationModule2.modules_id,
                permissions_name = _applicationModule2Permission1
            };
            _modelminiUGP.Permissions.Add(applicationModule2Permission1);
            _modelminiUGP.PermissionsMembers.Add(new ugp_permissionsmembers()
            {
                permissions_id = applicationModule2Permission1.permissions_id,
                permissionsmembers_allowdeny = 1,
                users_id = null,
                groups_id = null
            });
            ugp_modules applicationModule4 = new ugp_modules()
            {
                applications_id = application.applications_id,
                modules_name = _applicationModule4
            };
            _modelminiUGP.Modules.Add(applicationModule4);
            ugp_permissions applicationModule4Permission1 = new ugp_permissions()
            {
                modules_id = applicationModule4.modules_id,
                permissions_name = _applicationModule4Permission1
            };
            _modelminiUGP.Permissions.Add(applicationModule4Permission1);
            ugp_permissions applicationModule4Permission2 = new ugp_permissions()
            {
                modules_id = applicationModule4.modules_id,
                permissions_name = _applicationModule4Permission2
            };
            _modelminiUGP.Permissions.Add(applicationModule4Permission2);
            _modelminiUGP.PermissionsMembers.Add(new ugp_permissionsmembers()
            {
                permissions_id = applicationModule4Permission1.permissions_id,
                permissionsmembers_allowdeny = 1,
                users_id = null,
                groups_id = null
            });
            _modelminiUGP.PermissionsMembers.Add(new ugp_permissionsmembers()
            {
                permissions_id = applicationModule4Permission2.permissions_id,
                permissionsmembers_allowdeny = 1,
                users_id = null,
                groups_id = null
            });
            if (addViewAllApplication)
            {
                ugp_modules applicationModule3 = new ugp_modules()
                {
                    applications_id = application.applications_id,
                    modules_name = _applicationModule3
                };
                _modelminiUGP.Modules.Add(applicationModule3);
                ugp_permissions permissions_id3 = new ugp_permissions()
                {
                    modules_id = applicationModule3.modules_id,
                    permissions_name = _applicationModule3Permission1
                };
                _modelminiUGP.Permissions.Add(permissions_id3);
                _modelminiUGP.PermissionsMembers.Add(new ugp_permissionsmembers()
                {
                    permissions_id = permissions_id3.permissions_id,
                    permissionsmembers_allowdeny = 1,
                    users_id = null,
                    groups_id = null
                });
            }
        }

        /// <summary>
        /// Remove permissions
        /// </summary>
        public void PermissionsRemove(string application)
        {
            int[] permissionsmembers_ids = new int[] { };
            int[] permissions_ids = new int[] { };
            int[] modules_ids = new int[] { };
            int[] applications_ids = new int[] { };
            applications_ids = _modelminiUGP.Applications.List(r => r.applications_name == application).Select(r => r.applications_id).Distinct().ToArray();
            modules_ids = _modelminiUGP.Modules.List(r => applications_ids.Contains(r.applications_id)).Select(r => r.modules_id).Distinct().ToArray();
            permissions_ids = _modelminiUGP.Permissions.List(r => modules_ids.Contains(r.modules_id)).Select(r => r.permissions_id).Distinct().ToArray();
            permissionsmembers_ids = _modelminiUGP.PermissionsMembers.List(r => permissions_ids.Contains(r.permissions_id)).Select(r => r.permissionsmembers_id).Distinct().ToArray();
            _modelminiUGP.PermissionsMembers.Remove(_modelminiUGP.PermissionsMembers.List(r => permissionsmembers_ids.Contains(r.permissionsmembers_id)).ToArray());
            _modelminiUGP.Permissions.Remove(_modelminiUGP.Permissions.List(r => permissions_ids.Contains(r.permissions_id)).ToArray());
            _modelminiUGP.Modules.Remove(_modelminiUGP.Modules.List(r => modules_ids.Contains(r.modules_id)).ToArray());
            _modelminiUGP.Applications.Remove(_modelminiUGP.Applications.List(r => applications_ids.Contains(r.applications_id)).ToArray());
        }

        /// <summary>
        /// Add settings
        /// </summary>
        public void SettingsAdd()
        {
            //add settings
            set_applications application = new set_applications()
            {
                applications_name = _application
            };
            _modelminiSettings.Applications.Add(application);
            set_applications applicationtest = new set_applications()
            {
                applications_name = _applicationtest
            };
            _modelminiSettings.Applications.Add(applicationtest);
            set_modules applicationModule1 = new set_modules()
            {
                applications_id = application.applications_id,
                modules_name = _applicationModule1
            };
            _modelminiSettings.Modules.Add(applicationModule1);
            set_modules applicationtestModule1 = new set_modules()
            {
                applications_id = applicationtest.applications_id,
                modules_name = _applicationtestModule1
            };
            _modelminiSettings.Modules.Add(applicationtestModule1);
            set_settings applicationModule1Setting1 = new set_settings()
            {
                modules_id = applicationModule1.modules_id,
                settings_name = _applicationModule1Setting1
            };
            _modelminiSettings.Settings.Add(applicationModule1Setting1);
            set_settings applicationtestModule1Setting1 = new set_settings()
            {
                modules_id = applicationModule1.modules_id,
                settings_name = _applicationtestModule1Setting1
            };
            _modelminiSettings.Settings.Add(applicationtestModule1Setting1);
            _modelminiSettings.SettingsValues.Add(new set_settingsvalues()
            {
                settings_id = applicationModule1Setting1.settings_id,
                users_id = null,
                settingsvalues_value = "test"
            });
            _modelminiSettings.SettingsValues.Add(new set_settingsvalues()
            {
                settings_id = applicationModule1Setting1.settings_id,
                users_id = _userid,
                settingsvalues_value = "test2"
            });
        }

        /// <summary>
        /// Remove settings
        /// </summary>
        public void SettingsRemove(string application)
        {
            int[] settingsvalues_ids = new int[] { };
            int[] settings_ids = new int[] { };
            int[] modules_ids = new int[] { };
            int[] applications_ids = new int[] { };
            applications_ids = _modelminiSettings.Applications.List(r => r.applications_name == application).Select(r => r.applications_id).Distinct().ToArray();
            modules_ids = _modelminiSettings.Modules.List(r => applications_ids.Contains(r.applications_id)).Select(r => r.modules_id).Distinct().ToArray();
            settings_ids = _modelminiSettings.Settings.List(r => modules_ids.Contains(r.modules_id)).Select(r => r.settings_id).Distinct().ToArray();
            settingsvalues_ids = _modelminiSettings.SettingsValues.List(r => settings_ids.Contains(r.settings_id)).Select(r => r.settingsvalues_id).Distinct().ToArray();
            _modelminiSettings.SettingsValues.Remove(_modelminiSettings.SettingsValues.List(r => settingsvalues_ids.Contains(r.settingsvalues_id)).ToArray());
            _modelminiSettings.Settings.Remove(_modelminiSettings.Settings.List(r => settings_ids.Contains(r.settings_id)).ToArray());
            _modelminiSettings.Modules.Remove(_modelminiSettings.Modules.List(r => modules_ids.Contains(r.modules_id)).ToArray());
            _modelminiSettings.Applications.Remove(_modelminiSettings.Applications.List(r => applications_ids.Contains(r.applications_id)).ToArray());
        }

        /// <summary>
        /// User group add
        /// </summary>
        public void UsersGroupsAdd()
        {
            //add users
            try
            {
                _modelminiUGP.Users.Add(new ugp_users() { users_username = "Test_User104", users_displayname = "Test_User104" });
            }
            catch { }
        }

        /// <summary>
        /// User group remove
        /// </summary>
        public void UsersGroupsRemove()
        {
            try
            {
                _modelminiUGP.Users.Remove(_modelminiUGP.Users.FirstOrDefault(r => r.users_username == "Test_User104"));
            }
            catch { }
        }

    }
}