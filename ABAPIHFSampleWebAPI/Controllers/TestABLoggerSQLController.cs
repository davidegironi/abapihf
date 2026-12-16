using AB.API.HF;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;

namespace AB.APIHFSample.WebAPI.Controllers
{
    public class TestABLoggerSQLController : GenericController
    {
        public TestABLoggerSQLController(IABAPIControllerInjector injector)
            : base(injector)
        { }

        [HttpGet]
        public HttpResponseMessage Get(HttpRequestMessage request)
        {
            LoggerSQL.Log(Logger.ABLoggerSQL.Action.SELECT, null, null, null, null, null, null);
            return APIResponder.WriteOK(request, new { test = true });
        }
    }
}
