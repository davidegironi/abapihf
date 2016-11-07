using AB.API.HF;
using AB.Permissions;

namespace WebApplication1.Controllers
{
    public class TestABPermissionsController : GenericController
    {
        public TestABPermissionsController(IABAPIControllerInjector injector)
            : base(injector)
        { }

        public override void Setup()
        {
            customPermissionsSchema.Add(new ABPermissionsClient.PermissionsSchema.Permission(APIAgent.ApplicationName, this.GetType().Name, "permissionx"));
        }
    }
}
