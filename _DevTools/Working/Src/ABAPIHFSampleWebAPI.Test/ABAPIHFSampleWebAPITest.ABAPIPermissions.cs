using AB.API.HF;
using AB.API.HF.Controllers;
using AB.APIHFSample.WebAPI.Controllers;
using NUnit.Framework;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Script.Serialization;

namespace AB.APIHFSample.WebAPI.Test
{
    [TestFixture]
    public partial class ABAPIHFSampleWebAPITest
    {
        [Test]
        public void ABAPIPermissions_PostSingle()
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

        [Test]
        public void ABAPIPermissions_PostAll()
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
                application = _application
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPIPermissionsController.PostAllResponse>(response.Content.ReadAsStringAsync().Result)).applications.Count(), Is.EqualTo(1));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPIPermissionsController.PostAllResponse>(response.Content.ReadAsStringAsync().Result)).applications.FirstOrDefault(r => r.name == _application).modules.Count(), Is.EqualTo(2));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPIPermissionsController.PostAllResponse>(response.Content.ReadAsStringAsync().Result)).applications.FirstOrDefault(r => r.name == _application).modules.FirstOrDefault(r => r.name == _applicationModule1), Is.EqualTo(null));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPIPermissionsController.PostAllResponse>(response.Content.ReadAsStringAsync().Result)).applications.FirstOrDefault(r => r.name == _application).modules.FirstOrDefault(r => r.name == "invalid module"), Is.EqualTo(null));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPIPermissionsController.PostAllResponse>(response.Content.ReadAsStringAsync().Result)).applications.FirstOrDefault(r => r.name == _application).modules.FirstOrDefault(r => r.name == _applicationModule2).permissions.Count(), Is.EqualTo(1));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPIPermissionsController.PostAllResponse>(response.Content.ReadAsStringAsync().Result)).applications.FirstOrDefault(r => r.name == _application).modules.FirstOrDefault(r => r.name == _applicationModule3), Is.EqualTo(null));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPIPermissionsController.PostAllResponse>(response.Content.ReadAsStringAsync().Result)).applications.FirstOrDefault(r => r.name == _application).modules.FirstOrDefault(r => r.name == _applicationModule4).permissions.Count(), Is.EqualTo(2));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPIPermissionsController.PostAllResponse>(response.Content.ReadAsStringAsync().Result)).applications.FirstOrDefault(r => r.name == _application).modules.FirstOrDefault(r => r.name == _applicationModule4).permissions.FirstOrDefault(r => r.name == "invalid permission"), Is.EqualTo(null));

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPIPermissionsController.PostRequest()
            {
                application = _applicationtest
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
                application = _applicationtest
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPIPermissionsController.PostRequest()
            {
                application = null,
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPIPermissionsController.PostAllResponse>(response.Content.ReadAsStringAsync().Result)).applications.Count(), Is.EqualTo(2));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPIPermissionsController.PostAllResponse>(response.Content.ReadAsStringAsync().Result)).applications.FirstOrDefault(r => r.name == _application).modules.Count(), Is.EqualTo(3));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPIPermissionsController.PostAllResponse>(response.Content.ReadAsStringAsync().Result)).applications.FirstOrDefault(r => r.name == _application).modules.FirstOrDefault(r => r.name == _applicationModule1), Is.EqualTo(null));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPIPermissionsController.PostAllResponse>(response.Content.ReadAsStringAsync().Result)).applications.FirstOrDefault(r => r.name == _application).modules.FirstOrDefault(r => r.name == _applicationModule2).permissions.Count(), Is.EqualTo(1));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPIPermissionsController.PostAllResponse>(response.Content.ReadAsStringAsync().Result)).applications.FirstOrDefault(r => r.name == _application).modules.FirstOrDefault(r => r.name == _applicationModule3).permissions.Count(), Is.EqualTo(1));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPIPermissionsController.PostAllResponse>(response.Content.ReadAsStringAsync().Result)).applications.FirstOrDefault(r => r.name == _application).modules.FirstOrDefault(r => r.name == _applicationModule4).permissions.Count(), Is.EqualTo(2));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPIPermissionsController.PostAllResponse>(response.Content.ReadAsStringAsync().Result)).applications.FirstOrDefault(r => r.name == _applicationtest).modules.Count(), Is.EqualTo(1));

            PermissionsRemove(_application);
            PermissionsRemove(_applicationtest);
            UsersGroupsRemove();
        }
    }
}
