using AB.API.HF;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;

namespace AB.APIHFSample.WebAPI.Controllers
{
    public class TestABLoggerEventsController : GenericController
    {
        public TestABLoggerEventsController(IABAPIControllerInjector injector)
            : base(injector)
        { }

        [HttpGet]
        public HttpResponseMessage Get(HttpRequestMessage request)
        {
            LoggerEvents.Log(Logger.ABLoggerEvents.Level.INFO, "EventTest", "test");
            return APIResponder.WriteOK(request, new { test = true });
        }
    }
}
