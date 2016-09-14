using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace AB.API.HF.ABAPIControllers
{
    public class ABAPINotFoundController : ApiController
    {
        [ActionName("NotFound")]
        [HttpGet, HttpPost, HttpPut, HttpDelete, HttpHead, HttpOptions, AcceptVerbs("PATCH")]
        public HttpResponseMessage Get()
        {
            HttpRequestMessage request = ABAPIHttpHelper.BuildHttpRequestMessage();
            HttpResponseMessage ret = request.CreateResponse(HttpStatusCode.NotFound, new
            {
                errors = new string[] { ABAPIAgentMessages.NotFound }
            });
            return ret;
        }
    }
}
