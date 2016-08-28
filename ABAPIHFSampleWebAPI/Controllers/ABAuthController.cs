using AB.API.HF;
using AB.API.HF.Controllers;

namespace AB.APIHFSample.WebAPI.Controllers
{
    public class ABAuthController : ABAPIAuthController
    {
        public ABAuthController(IABAPIControllerInjector injector)
            : base(injector)
        { }
    }
}