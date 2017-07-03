using AB.API.HF;
using AB.API.HF.Controllers;
using AB.APIHFSample.WebAPI.Controllers;
using NUnit.Framework;
using System.Net;
using System.Net.Http;

namespace AB.APIHFSample.WebAPI.Test
{
    [TestFixture]
    public partial class ABAPIHFSampleWebAPITest
    {
        [Test]
        public void ABAPIPermissions_Post()
        {
            SetDefaultInjector();
            Logout();

            if (!_injector.IsPermissionsEnabled)
                return;

            HttpResponseMessage response = null;
            ABPermissionsController controller = null;

            PermissionsRemove(_application);
            PermissionsRemove(_applicationtest);
            UsersGroupsRemove();
            UsersGroupsAdd();
            PermissionsAdd(false);

            //do login
            Login();

            controller = new ABPermissionsController(_injector);

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPIPermissionsController.PostRequest()
            {
                application = _application,
                module = _applicationModule2,
                permission = _applicationModule2Permission1
            });

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPIPermissionsController.PostRequest()
            {
                module = _applicationModule2,
                permission = _applicationModule2Permission1
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPIPermissionsController.PostRequest()
            {
                module = _applicationModule2
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPIPermissionsController.PostRequest()
            {
                application = _application,
                permission = _applicationModule2Permission1
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPIPermissionsController.PostRequest()
            {
                application = _application,
                module = _applicationModule2,
                permission = "notloadedpermission_"
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPIPermissionsController.PostRequest()
            {
                application = _application,
                module = "invalid module",
                permission = _applicationModule2Permission1
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPIPermissionsController.PostRequest()
            {
                application = _applicationtest,
                module = _applicationtestModule1,
                permission = _applicationtestModule1Permission1
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));

            //do login
            PermissionsRemove(_application);
            PermissionsRemove(_applicationtest);
            UsersGroupsRemove();
            UsersGroupsAdd();
            PermissionsAdd(true);
            Login();

            controller = new ABPermissionsController(_injector);

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPIPermissionsController.PostRequest()
            {
                application = _applicationtest,
                module = _applicationtestModule1,
                permission = _applicationtestModule1Permission1
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            PermissionsRemove(_application);
            PermissionsRemove(_applicationtest);
            UsersGroupsRemove();
        }
    }
}
