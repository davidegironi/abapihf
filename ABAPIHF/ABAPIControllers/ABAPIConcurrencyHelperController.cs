#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.DataConcurrencyHelper;
using System;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;

namespace AB.API.HF.Controllers
{
    public class ABAPIConcurrencyHelperController : GenericController
    {
        /// <summary>
        /// Post request
        /// </summary>
        public class PostRequest
        {
            public string database { get; set; }
            public string table { get; set; }
            public string recordid { get; set; }
        }

        /// <summary>
        /// Post response
        /// </summary>
        public class PostResponse
        {
            public bool locked { get; set; }
        }

        /// <summary>
        /// Put request
        /// </summary>
        public class PutRequest
        {
            public string database { get; set; }
            public string table { get; set; }
            public string recordid { get; set; }
        }

        /// <summary>
        /// Put response
        /// </summary>
        public class PutResponse
        {
            public bool locked { get; set; }
        }

        /// <summary>
        /// Delete request
        /// </summary>
        public class DeleteRequest
        {
            public string database { get; set; }
            public string table { get; set; }
            public string recordid { get; set; }
        }

        /// <summary>
        /// Post response
        /// </summary>
        public class DeleteResponse
        {
            public bool locked { get; set; }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="injector"></param>
        public ABAPIConcurrencyHelperController(IABAPIControllerInjector injector)
            : base(injector)
        { }

        /// <summary>
        /// Check if a resource is locked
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

            //check concurrency helper is enabled
            if (!isConcurrencyHelperEnabled)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ConcurrencyHelperIsDisabled });

            //check parameters
            if (String.IsNullOrEmpty(body.database))
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ParameterMissing });
            if (String.IsNullOrEmpty(body.table))
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ParameterMissing });
            if (String.IsNullOrEmpty(body.recordid))
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ParameterMissing });

            //concurrency check
            Nullable<ABDataConcurrencyHelper.Status> concurrencyStatus = ConcurrencyHelper.GetStatus(body.database, body.table, body.recordid);
            if (concurrencyStatus != null)
            {
                if ((ABDataConcurrencyHelper.Status)concurrencyStatus == ABDataConcurrencyHelper.Status.Editing)
                    return APIResponder.WriteOK(request, new PostResponse() { locked = true });
                else
                    return APIResponder.WriteOK(request, new PostResponse() { locked = false });
            }
            else
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ConcurrencyStatusUnknown });
        }

        /// <summary>
        /// Lock a resource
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
            
            //check concurrency helper is enabled
            if (!isConcurrencyHelperEnabled)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ConcurrencyHelperIsDisabled });

            //check parameters
            if (String.IsNullOrEmpty(body.database))
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ParameterMissing });
            if (String.IsNullOrEmpty(body.table))
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ParameterMissing });
            if (String.IsNullOrEmpty(body.recordid))
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ParameterMissing });

            //concurrency check
            Nullable<ABDataConcurrencyHelper.Status> concurrencyStatus = ConcurrencyHelper.GetStatus(body.database, body.table, body.recordid);
            if (concurrencyStatus != null)
            {
                if ((ABDataConcurrencyHelper.Status)concurrencyStatus == ABDataConcurrencyHelper.Status.Editing)
                    return APIResponder.WriteOK(request, new PostResponse() { locked = true });
            }
            if (ConcurrencyHelper.SetStatus(body.database, body.table, body.recordid, APIAgent.ApplicationName, APIAgent.GetUsernameByToken(authToken), ABDataConcurrencyHelper.Status.Editing))
                return APIResponder.WriteOK(request, new PutResponse() { locked = true });
            else
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ConcurrencyStatusErrorUpdate });
        }

        /// <summary>
        /// Unlock a resource
        /// </summary>
        /// <param name="request"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        [HttpDelete]
        public HttpResponseMessage Delete(HttpRequestMessage request, [FromBody]DeleteRequest body)
        {
            //check login
            if (!APIAgent.IsLogin(authToken))
                return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.NotLoggedIn });

            //check concurrency helper is enabled
            if (!isConcurrencyHelperEnabled)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ConcurrencyHelperIsDisabled });

            //check parameters
            if (String.IsNullOrEmpty(body.database))
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ParameterMissing });
            if (String.IsNullOrEmpty(body.table))
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ParameterMissing });
            if (String.IsNullOrEmpty(body.recordid))
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ParameterMissing });

            //concurrency check
            if (ConcurrencyHelper.ResetStatus(body.database, body.table, body.recordid))
                return APIResponder.WriteOK(request, new DeleteResponse() { locked = false });
            else
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ConcurrencyStatusErrorUpdate });
        }

    }

}