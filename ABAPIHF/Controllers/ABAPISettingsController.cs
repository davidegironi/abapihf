#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Permissions;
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
        /// Get body
        /// </summary>
        public class GetRequest
        {
            public string application { get; set; }
            public string module { get; set; }
            public string setting { get; set; }
        }

        /// <summary>
        /// Post Body
        /// </summary>
        public class PostRequest : GetRequest
        {
            public string value { get; set; }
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
            if (!APIAgent.IsLogin(authToken))
                APIResponder.WriteForbidden(request, new string[] { "Not logged in." });

            if (body.application != APIAgent.ApplicationName)
            {
                if (!CheckPermission(CustomPermissions.ViewAllApplication.ToString()))
                    APIResponder.WriteForbidden(request, new string[] { "Can not perform this operation." });
            }

            string setting = body.setting;
            string value = GetSetting(body.application, body.module, body.setting);
            if (value != null)
                return APIResponder.WriteOK(request, new { setting = value });
            else
                return APIResponder.WriteInternalServerError(request, new string[] { "Can not get the setting value." });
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
            if (!APIAgent.IsLogin(authToken))
                APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.NotLoggedIn });

            if (body.application != APIAgent.ApplicationName)
            {
                if (!CheckPermission(CustomPermissions.ViewAllApplication.ToString()))
                    APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.PermissionDenied });
            }

            if (SetSetting(body.application, body.module, body.setting, body.value))
                return APIResponder.WriteOK(request, new { upserted = true });
            else
                return APIResponder.WriteInternalServerError(request, new string[] { "Can not set the setting value." });
        }
    }

}