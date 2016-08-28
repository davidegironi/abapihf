using AB.API.HF;
using AB.Permissions;
using System.Web.Http;

namespace WebApplication1.Controllers
{
    public class PermissionstestController : GenericController
    {
        public PermissionstestController(IABAPIControllerInjector injector)
            : base(injector)
        { }

        public override void Setup()
        {
            customPermissionsSchema.Add(new ABPermissionsClient.PermissionsSchema.Permission(APIAgent.ApplicationName, this.GetType().Name, "permissionx"));
        }

        [HttpGet]
        public object Get()
        {
            return new object[]
            {
                CheckPermission("permissionx"),
                CheckPermission("permissiony")
            };
        }
    }
}
