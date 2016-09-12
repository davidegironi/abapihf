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
    public class ABAPIPermissionsController : GenericController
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
            public string permission { get; set; }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="injector"></param>
        public ABAPIPermissionsController(IABAPIControllerInjector injector)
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
        /// Get a permission
        /// </summary>
        /// <param name="request"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        [HttpGet]
        public HttpResponseMessage Get(HttpRequestMessage request, [FromBody]GetRequest body)
        {
            if (!APIAgent.IsLogin(authToken))
                APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.NotLoggedIn });

            if (body.application != APIAgent.ApplicationName)
            {
                if (!CheckPermission(CustomPermissions.ViewAllApplication.ToString()))
                    APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.PermissionDenied });
            }

            string permission = body.permission;
            if (CheckPermission(body.application, body.module, body.permission))
                return APIResponder.WriteOK(request, new { permission = true });
            else
                return APIResponder.WriteOK(request, new { permission = false });
        }

    }

}