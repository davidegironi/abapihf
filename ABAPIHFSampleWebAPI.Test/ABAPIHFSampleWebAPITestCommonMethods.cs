using AB.API.HF;
using AB.API.HF.Controllers;
using AB.APIHFSample.WebAPI.Controllers;
using AB.Permissions.Model;
using AB.Settings.Model;
using AB.UsersGroups.Model;
#if NETFRAMEWORK
using AB.Permissions.Model.Entity;
using AB.Settings.Model.Entity;
using AB.UsersGroups.Model.Entity;
#else
using AB.Permissions.Model.Entity.Models;
using AB.Settings.Model.Entity.Models;
using AB.UsersGroups.Model.Entity.Models;
#endif
using NUnit.Framework;
using System.Linq;
using System.Net.Http;
using Newtonsoft.Json;

namespace AB.APIHFSample.WebAPI.Test
{
    [TestFixture]
    public partial class ABAPIHFSampleWebAPITest
    {
        private string _loginToken = null;

        private ABPermissionsModel _modelPermissions = null;
        private ABSettingsModel _modelSettings = null;
        private ABUsersGroupsModel _modelUsersGroups = null;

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
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), JsonConvert.SerializeObject(new
            {
                username = "testuser",
                password = "123456"
            }));
            ret = JsonConvert.DeserializeObject<ABAPIAuthController.PostResponse>(response.Content.ReadAsStringAsync().Result).token;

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
            ret = JsonConvert.DeserializeObject<ABAPIAuthController.PostResponse>(response.Content.ReadAsStringAsync().Result).token;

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
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), JsonConvert.SerializeObject(new
            {
                username = username,
                password = password
            }));
            ret = JsonConvert.DeserializeObject<ABAPIAuthController.PostResponse>(response.Content.ReadAsStringAsync().Result).token;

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
            ret = JsonConvert.DeserializeObject<ABAPIAuthController.PostResponse>(response.Content.ReadAsStringAsync().Result).token;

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
            _modelPermissions.Applications.Add(application);
            ugp_applications applicationtest = new ugp_applications()
            {
                applications_name = _applicationtest
            };
            _modelPermissions.Applications.Add(applicationtest);
            ugp_modules applicationModule1 = new ugp_modules()
            {
                applications_id = application.applications_id,
                modules_name = _applicationModule1
            };
            _modelPermissions.Modules.Add(applicationModule1);
            ugp_modules applicationtestModule1 = new ugp_modules()
            {
                applications_id = applicationtest.applications_id,
                modules_name = _applicationtestModule1
            };
            _modelPermissions.Modules.Add(applicationtestModule1);
            ugp_modules applicationModule2 = new ugp_modules()
            {
                applications_id = application.applications_id,
                modules_name = _applicationModule2
            };
            _modelPermissions.Modules.Add(applicationModule2);
            _modelPermissions.Permissions.Add(new ugp_permissions()
            {
                modules_id = applicationModule1.modules_id,
                permissions_name = _applicationModule1Permission1
            });
            ugp_permissions applicationtestModule1Permission1 = new ugp_permissions()
            {
                modules_id = applicationtestModule1.modules_id,
                permissions_name = _applicationtestModule1Permission1
            };
            _modelPermissions.Permissions.Add(applicationtestModule1Permission1);
            _modelPermissions.PermissionsMembers.Add(new ugp_permissionsmembers()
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
            _modelPermissions.Permissions.Add(applicationModule2Permission1);
            _modelPermissions.PermissionsMembers.Add(new ugp_permissionsmembers()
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
            _modelPermissions.Modules.Add(applicationModule4);
            ugp_permissions applicationModule4Permission1 = new ugp_permissions()
            {
                modules_id = applicationModule4.modules_id,
                permissions_name = _applicationModule4Permission1
            };
            _modelPermissions.Permissions.Add(applicationModule4Permission1);
            ugp_permissions applicationModule4Permission2 = new ugp_permissions()
            {
                modules_id = applicationModule4.modules_id,
                permissions_name = _applicationModule4Permission2
            };
            _modelPermissions.Permissions.Add(applicationModule4Permission2);
            _modelPermissions.PermissionsMembers.Add(new ugp_permissionsmembers()
            {
                permissions_id = applicationModule4Permission1.permissions_id,
                permissionsmembers_allowdeny = 1,
                users_id = null,
                groups_id = null
            });
            _modelPermissions.PermissionsMembers.Add(new ugp_permissionsmembers()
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
                _modelPermissions.Modules.Add(applicationModule3);
                ugp_permissions permissions_id3 = new ugp_permissions()
                {
                    modules_id = applicationModule3.modules_id,
                    permissions_name = _applicationModule3Permission1
                };
                _modelPermissions.Permissions.Add(permissions_id3);
                _modelPermissions.PermissionsMembers.Add(new ugp_permissionsmembers()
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
            var applications = _modelPermissions.Applications.List(r => r.applications_name == application).ToArray();
            var modules = applications.SelectMany(item => _modelPermissions.Modules.List(r => r.applications_id == item.applications_id)).ToArray();
            var permissions = modules.SelectMany(item => _modelPermissions.Permissions.List(r => r.modules_id == item.modules_id)).ToArray();
            var permissionsmembers = permissions.SelectMany(item => _modelPermissions.PermissionsMembers.List(r => r.permissions_id == item.permissions_id)).ToArray();
            _modelPermissions.PermissionsMembers.Remove(permissionsmembers);
            _modelPermissions.Permissions.Remove(permissions);
            _modelPermissions.Modules.Remove(modules);
            _modelPermissions.Applications.Remove(applications);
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
            _modelSettings.Applications.Add(application);
            set_applications applicationtest = new set_applications()
            {
                applications_name = _applicationtest
            };
            _modelSettings.Applications.Add(applicationtest);
            set_modules applicationModule1 = new set_modules()
            {
                applications_id = application.applications_id,
                modules_name = _applicationModule1
            };
            _modelSettings.Modules.Add(applicationModule1);
            set_modules applicationtestModule1 = new set_modules()
            {
                applications_id = applicationtest.applications_id,
                modules_name = _applicationtestModule1
            };
            _modelSettings.Modules.Add(applicationtestModule1);
            set_settings applicationModule1Setting1 = new set_settings()
            {
                modules_id = applicationModule1.modules_id,
                settings_name = _applicationModule1Setting1
            };
            _modelSettings.Settings.Add(applicationModule1Setting1);
            set_settings applicationtestModule1Setting1 = new set_settings()
            {
                modules_id = applicationModule1.modules_id,
                settings_name = _applicationtestModule1Setting1
            };
            _modelSettings.Settings.Add(applicationtestModule1Setting1);
            _modelSettings.SettingsValues.Add(new set_settingsvalues()
            {
                settings_id = applicationModule1Setting1.settings_id,
                users_id = null,
                settingsvalues_value = "test"
            });
            _modelSettings.SettingsValues.Add(new set_settingsvalues()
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
            var applications = _modelSettings.Applications.List(r => r.applications_name == application).ToArray();
            var modules = applications.SelectMany(item => _modelSettings.Modules.List(r => r.applications_id == item.applications_id)).ToArray();
            var settings = modules.SelectMany(item => _modelSettings.Settings.List(r => r.modules_id == item.modules_id)).ToArray();
            var settingsvalues = settings.SelectMany(item => _modelSettings.SettingsValues.List(r => r.settings_id == item.settings_id)).ToArray();
            _modelSettings.SettingsValues.Remove(settingsvalues);
            _modelSettings.Settings.Remove(settings);
            _modelSettings.Modules.Remove(modules);
            _modelSettings.Applications.Remove(applications);
        }

        /// <summary>
        /// User group add
        /// </summary>
        public void UsersGroupsAdd()
        {
            //add users
            try
            {
                _modelUsersGroups.Users.Add(new ugp_users() { users_username = "Test_User104", users_displayname = "Test_User104" });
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
                _modelUsersGroups.Users.Remove(_modelUsersGroups.Users.FirstOrDefault(r => r.users_username == "Test_User104"));
            }
            catch { }
        }

    }
}