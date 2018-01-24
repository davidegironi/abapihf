using AB.API.HF;
using AB.Settings;

namespace WebApplication1.Controllers
{
    public class TestABSettingsController : GenericController
    {
        public TestABSettingsController(IABAPIControllerInjector injector)
            : base(injector)
        { }

        public override void Setup()
        {
            customSettingsSchema.Add(new ABSettingsClient.SettingsSchema.Setting(APIAgent.ApplicationName, this.GetType().Name, "settingx", "", "defaultvalue"));
        }
    }
}
