using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AB.API.HF
{
    internal static class ABAPIHttpMessageCompatibilityExtensions
    {
        public static HttpResponseMessage CreateResponse<T>(this HttpRequestMessage request, HttpStatusCode statusCode, T value)
        {
            return new HttpResponseMessage(statusCode)
            {
                RequestMessage = request,
                Content = new StringContent(JsonConvert.SerializeObject(value), Encoding.UTF8, "application/json")
            };
        }

        public static IEnumerable<KeyValuePair<string, string>> GetQueryNameValuePairs(this HttpRequestMessage request)
        {
            string query = request.RequestUri?.Query;
            if (String.IsNullOrEmpty(query))
                return Enumerable.Empty<KeyValuePair<string, string>>();

            return query.TrimStart('?')
                .Split(new[] { '&' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(part => part.Split(new[] { '=' }, 2))
                .Select(pair => new KeyValuePair<string, string>(
                    Uri.UnescapeDataString(pair[0].Replace('+', ' ')),
                    pair.Length > 1 ? Uri.UnescapeDataString(pair[1].Replace('+', ' ')) : String.Empty))
                .ToArray();
        }
    }

    internal sealed class ABAPIHttpRequestMessageModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder GetBinder(ModelBinderProviderContext context)
        {
            return context.Metadata.ModelType == typeof(HttpRequestMessage)
                ? new ABAPIHttpRequestMessageModelBinder()
                : null;
        }
    }

    internal sealed class ABAPIHttpRequestMessageModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            bindingContext.Result = ModelBindingResult.Success(ABAPIHttpHelper.BuildHttpRequestMessage());
            return Task.CompletedTask;
        }
    }

    internal sealed class ABAPIHttpResponseMessageOutputFormatter : IOutputFormatter
    {
        public bool CanWriteResult(OutputFormatterCanWriteContext context)
        {
            return context.Object is HttpResponseMessage;
        }

        public async Task WriteAsync(OutputFormatterWriteContext context)
        {
            var message = (HttpResponseMessage)context.Object;
            var response = context.HttpContext.Response;
            response.StatusCode = (int)message.StatusCode;

            foreach (var header in message.Headers)
                response.Headers[header.Key] = header.Value.ToArray();

            if (message.Content == null)
                return;

            foreach (var header in message.Content.Headers)
                response.Headers[header.Key] = header.Value.ToArray();

            using (Stream content = await message.Content.ReadAsStreamAsync())
                await content.CopyToAsync(response.Body);
        }
    }
}
