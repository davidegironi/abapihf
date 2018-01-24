using AB.API.HF;
using System.Net.Http;
using System.Web.Http;

namespace AB.APIHFSample.WebAPI.Controllers
{
    public class TestABAPIWebLoggerExceptionsController : GenericController
    {
        public TestABAPIWebLoggerExceptionsController(IABAPIControllerInjector injector)
            : base(injector)
        { }

        [HttpGet]
        public HttpResponseMessage Get(HttpRequestMessage request)
        {
            throw new System.Exception("Text Exceptions");
        }
    }
}
