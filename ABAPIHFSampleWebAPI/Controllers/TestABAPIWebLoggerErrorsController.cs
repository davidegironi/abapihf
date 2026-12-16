using AB.API.HF;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;

namespace AB.APIHFSample.WebAPI.Controllers
{
    public class TestABAPIWebLoggerErrorsController : GenericController
    {
        public TestABAPIWebLoggerErrorsController(IABAPIControllerInjector injector)
            : base(injector)
        { }

        [HttpGet]
        public HttpResponseMessage Get(HttpRequestMessage request)
        {
            return APIResponder.WriteInternalServerError(request, new string[] { "Error test." });
        }
    }
}
