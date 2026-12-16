#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http.Extensions;

namespace AB.API.HF
{
    public class ABAPIHttpHelper
    {
        /// <summary>
        /// Get headers to dictionary list
        /// </summary>
        /// <param name="headers"></param>
        /// <returns></returns>
        public static IDictionary<string, IEnumerable<string>> HeadersToDictionary(HttpRequestHeaders headers)
        {
            IDictionary<string, IEnumerable<string>> ret = new Dictionary<string, IEnumerable<string>>();
            foreach (KeyValuePair<string, IEnumerable<string>> header in headers)
                ret.Add(header.Key, header.Value);
            return ret;
        }

        /// <summary>
        /// Build a HttpRequestMessage
        /// </summary>
        /// <returns></returns>
        public static HttpRequestMessage BuildHttpRequestMessage()
        {
            var request = new HttpRequestMessage();
            var context = ABAPIWebApiConfig.HttpContextAccessor?.HttpContext;

            if (context != null)
            {
                try
                {
                    request.RequestUri = new System.Uri(context.Request.GetDisplayUrl());
                    request.Method = new HttpMethod(context.Request.Method);
                    foreach (var header in context.Request.Headers)
                        request.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray());
                }
                catch
                {
                    request = new HttpRequestMessage();
                }
            }

            return request;
        }
    }
}
