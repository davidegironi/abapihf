using AB.API.HF;
using AB.API.HF.Controllers;

namespace AB.APIHFSample.WebAPI.Controllers
{
    public class ABSettingsController : ABAPISettingsController
    {
        public ABSettingsController(IABAPIControllerInjector injector)
            : base(injector)
        { }
    }
}