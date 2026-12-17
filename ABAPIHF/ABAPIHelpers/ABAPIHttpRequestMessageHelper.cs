#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;

namespace AB.API.HF
{
    public static class ABAPIHttpRequestMessageHelper
    {
        /// <summary>
        /// Returns a dictionary of query strings
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static Dictionary<string, string> GetQueryStrings(this HttpRequestMessage request)
        {
            return request.GetQueryNameValuePairs().ToDictionary(kv => kv.Key, kv => kv.Value, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Returns an individual query string value
        /// </summary>
        /// <param name="request"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetQueryString(this HttpRequestMessage request, string key)
        {
            IEnumerable<KeyValuePair<string, string>> queryStrings = request.GetQueryNameValuePairs();
            if (queryStrings == null)
                return null;
            KeyValuePair<string, string> match = queryStrings.FirstOrDefault(kv => string.Compare(kv.Key, key, true) == 0);
            if (string.IsNullOrEmpty(match.Value))
                return null;

            return match.Value;
        }

        /// <summary>
        /// Returns an individual HTTP Header value
        /// </summary>
        /// <param name="request"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetHeader(this HttpRequestMessage request, string key)
        {
            IEnumerable<string> keys = null;
            if (!request.Headers.TryGetValues(key, out keys))
                return null;

            return keys.First();
        }

        /// <summary>
        /// Retrieves an individual cookie from the cookies collection
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cookieName"></param>
        /// <returns></returns>
        public static string GetCookie(this HttpRequestMessage request, string cookieName)
        {
            IEnumerable<string> cookieHeaders;
            if (!request.Headers.TryGetValues("Cookie", out cookieHeaders))
                return null;

            foreach (string cookieHeader in cookieHeaders)
            {
                foreach (string cookie in cookieHeader.Split(';'))
                {
                    string[] parts = cookie.Trim().Split(new[] { '=' }, 2);
                    if (parts.Length == 2 && String.Equals(parts[0], cookieName, StringComparison.Ordinal))
                        return Uri.UnescapeDataString(parts[1]);
                }
            }

            return null;
        }
    }
}