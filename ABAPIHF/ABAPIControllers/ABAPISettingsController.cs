#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Permissions;
using System;
using System.Net.Http;
using System.Web.Http;

namespace AB.API.HF.Controllers
{
    public class ABAPISettingsController : GenericController
    {
        /// <summary>
        /// Custom control permissions
        /// </summary>
        public enum CustomPermissions { ViewAllApplication }

        /// <summary>
        /// Get request
        /// </summary>
        public class GetRequest
        {
            public string application { get; set; }
            public string module { get; set; }
            public string setting { get; set; }
        }

        /// <summary>
        /// Get response
        /// </summary>
        public class GetResponse
        {
            public string value { get; set; }
        }

        /// <summary>
        /// Post request
        /// </summary>
        public class PostRequest : GetRequest
        {
            public string value { get; set; }
        }

        /// <summary>
        /// Post response
        /// </summary>
        public class PostResponse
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
        [HttpGet]
        public HttpResponseMessage Get(HttpRequestMessage request, [FromBody]GetRequest body)
        {
            //check null application
            if (String.IsNullOrEmpty(body.application))
                body.application = APIAgent.ApplicationName;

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
                return APIResponder.WriteOK(request, new GetResponse() { value = value });
            else
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.InvalidSetting });
        }

        /// <summary>
        /// Update a setting
        /// </summary>
        /// <param name="request"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        [HttpPost]
        public HttpResponseMessage Post(HttpRequestMessage request, [FromBody]PostRequest body)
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
                return APIResponder.WriteOK(request, new PostResponse()
                {
                    upserted = true
                });
            else
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.InvalidSettingOrErrorUpserting });
        }
    }

}