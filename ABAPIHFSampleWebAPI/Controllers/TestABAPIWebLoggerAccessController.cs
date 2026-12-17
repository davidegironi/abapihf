using AB.API.HF;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;

namespace AB.APIHFSample.WebAPI.Controllers
{
    public class TestABAPIWebLoggerAccessController : GenericController
    {
        public TestABAPIWebLoggerAccessController(IABAPIControllerInjector injector)
            : base(injector)
        { }

        [HttpGet]
        public HttpResponseMessage Get(HttpRequestMessage request)
        {
            return APIResponder.WriteOK(request, new { test = true });
        }
    }
}
