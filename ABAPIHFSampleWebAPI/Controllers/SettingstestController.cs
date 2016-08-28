using AB.API.HF;
using AB.Settings;
using System.Web.Http;

namespace WebApplication1.Controllers
{
    public class SettingstestController : GenericController
    {
        public SettingstestController(IABAPIControllerInjector injector)
            : base(injector)
        { }

        public override void Setup()
        {
            customSettingsSchema.Add(new ABSettingsClient.SettingsSchema.Setting(APIAgent.ApplicationName, this.GetType().Name, "settingx", "", "defaultvalue"));
        }

        [HttpGet]
        public object Get()
        {
            return new object[]
            {
                GetSetting("settingx"),
                GetSetting("setting"),
            };
        }
    }
}
