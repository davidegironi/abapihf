#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using System.Web.Http.Hosting;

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
            HttpRequestMessage request = new HttpRequestMessage();

            if (HttpContext.Current != null)
            {
                try
                {
                    HttpRequestHeaders headers = new HttpClient().DefaultRequestHeaders;
                    request.RequestUri = HttpContext.Current.Request.Url;
                    request.Method = new HttpMethod(HttpContext.Current.Request.HttpMethod);
                }
                catch
                {
                    request = new HttpRequestMessage();
                }
            }
            else
                request = new HttpRequestMessage();

            request.Properties.Add(HttpPropertyKeys.HttpConfigurationKey, new HttpConfiguration());

            return request;
        }
    }
}
