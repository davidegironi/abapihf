#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Permissions;
using AB.Settings;
using System;
using System.Linq;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;

namespace AB.API.HF.Controllers
{
    public class ABAPISettingsController : GenericController
    {
        /// <summary>
        /// Custom control permissions
        /// </summary>
        public enum CustomPermissions { ViewAllApplication }

        /// <summary>
        /// Post request
        /// </summary>
        public class PostRequest
        {
            public string application { get; set; }
            public string module { get; set; }
            public string setting { get; set; }
        }

        /// <summary>
        /// Post response
        /// </summary>
        public class PostResponse
        {
            public string value { get; set; }
        }

        /// <summary>
        /// Post all response
        /// </summary>
        public class PostAllResponse
        {
            public class Application
            {
                public class Module
                {
                    public class Setting
                    {
                        public string name { get; set; }
                        public string value { get; set; }
                    }

                    public string name { get; set; }
                    public Setting[] settings { get; set; }

                    public Module()
                    {
                        settings = new Setting[] { };
                    }
                }

                public string name { get; set; }
                public Module[] modules { get; set; }

                public Application()
                {
                    modules = new Module[] { };
                }
            }

            public Application[] applications { get; set; }

            public PostAllResponse()
            {
                applications = new Application[] { };
            }
        }

        /// <summary>
        /// Put request
        /// </summary>
        public class PutRequest : PostRequest
        {
            public string value { get; set; }
        }

        /// <summary>
        /// Put response
        /// </summary>
        public class PutResponse
        {
            public bool upserted { get; set; }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="injector"></param>
        public ABAPISettingsController(IABAPIControllerInjector injector)
            : base(injector)
        { }

        /// <summary>
        /// Setup the controller
        /// </summary>
        public override void Setup()
        {
            customPermissionsSchema.Add(new ABPermissionsClient.PermissionsSchema.Permission(APIAgent.ApplicationName, this.GetType().Name, CustomPermissions.ViewAllApplication.ToString()));
        }

        /// <summary>
        /// Get a setting
        /// </summary>
        /// <param name="request"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        [HttpPost]
        public HttpResponseMessage Post(HttpRequestMessage request, [FromBody]PostRequest body)
        {
            //check null application
            if (String.IsNullOrEmpty(body.application))
                body.application = APIAgent.ApplicationName;

            if (String.IsNullOrEmpty(body.setting) && String.IsNullOrEmpty(body.module))
            {
                //get all settings

                //check all applications
                if (String.IsNullOrEmpty(body.application) && !CheckPermission(CustomPermissions.ViewAllApplication.ToString()))
                    return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.PermissionDenied });
                //check different application
                else if (body.application != APIAgent.ApplicationName && !CheckPermission(CustomPermissions.ViewAllApplication.ToString()))
                    return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.PermissionDenied });

                //get settings
                PostAllResponse response = new PostAllResponse();

                foreach (ABSettingsClient.SettingsSchema.Setting settings in GetSettings(body.application).ToList())
                {
                    PostAllResponse.Application application = response.applications.FirstOrDefault(r => r.name == settings.ApplicationName);
                    if (application == null)
                    {
                        response.applications = response.applications.Concat(new PostAllResponse.Application[] { new PostAllResponse.Application() { name = settings.ApplicationName } }).ToArray();
                        application = response.applications.FirstOrDefault(r => r.name == settings.ApplicationName);
                    }
                    PostAllResponse.Application.Module module = application.modules.FirstOrDefault(r => r.name == settings.ModuleName);
                    if (module == null)
                    {
                        application.modules = application.modules.Concat(new PostAllResponse.Application.Module[] { new PostAllResponse.Application.Module() { name = settings.ModuleName } }).ToArray();
                        module = application.modules.FirstOrDefault(r => r.name == settings.ModuleName);
                    }
                    PostAllResponse.Application.Module.Setting setting = module.settings.FirstOrDefault(r => r.name == settings.SettingName);
                    if (setting == null)
                        module.settings = module.settings.Concat(new PostAllResponse.Application.Module.Setting[] { new PostAllResponse.Application.Module.Setting() { name = settings.SettingName, value = settings.SettingDefaultvalue } }).ToArray();
                }

                return APIResponder.WriteOK(request, response);
            }
            else
            {
                //get single setting

                //check settings is enabled
                if (!isSettingsEnabled)
                    return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.SettingsIsDisabled });

                //check different application
                if (body.application != APIAgent.ApplicationName)
                {
                    if (!CheckPermission(CustomPermissions.ViewAllApplication.ToString()))
                        return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.PermissionDenied });
                }

                //check null setting
                if (String.IsNullOrEmpty(body.setting))
                    return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ParameterMissing });

                //check null module
                if (String.IsNullOrEmpty(body.module))
                    return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ParameterMissing });

                //check for setting
                string setting = body.setting;
                string value = GetSetting(body.application, body.module, body.setting);
                if (value != null)
                    return APIResponder.WriteOK(request, new PostResponse() { value = value });
                else
                    return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.InvalidSetting });
            }
        }

        /// <summary>
        /// Update a setting
        /// </summary>
        /// <param name="request"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        [HttpPut]
        public HttpResponseMessage Put(HttpRequestMessage request, [FromBody]PutRequest body)
        {
            //check login
            if (!APIAgent.IsLogin(authToken))
                return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.NotLoggedIn });

            //check settings is enabled
            if (!isSettingsEnabled)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.SettingsIsDisabled });

            //check null application
            if (String.IsNullOrEmpty(body.application))
                body.application = APIAgent.ApplicationName;

            //check different application
            if (body.application != APIAgent.ApplicationName)
            {
                if (!CheckPermission(CustomPermissions.ViewAllApplication.ToString()))
                    APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.PermissionDenied });
            }

            //check null settings
            if (String.IsNullOrEmpty(body.setting))
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ParameterMissing });

            //check null module
            if (String.IsNullOrEmpty(body.module))
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ParameterMissing });

            //set setting
            if (SetSetting(body.application, body.module, body.setting, body.value))
                return APIResponder.WriteOK(request, new PutResponse()
                {
                    upserted = true
                });
            else
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.InvalidSettingOrErrorUpserting });
        }
    }

}