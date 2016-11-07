using AB.API.HF;
using AB.API.HF.Controllers;
using AB.APIHFSample.WebAPI.Controllers;
using NUnit.Framework;
using System.Net;
using System.Net.Http;
using System.Web.Script.Serialization;

namespace AB.APIHFSample.WebAPI.Test
{
    [TestFixture]
    public partial class ABAPIHFSampleWebAPITest
    {
        [Test]
        public void ABAPISettings_Get()
        {
            SetDefaultInjector();
            Logout();

            if (!_injector.IsSettingsEnabled)
                return;

            HttpResponseMessage response = null;
            ABSettingsController controller = null;

            //not logged in
            SettingsRemove(_application);
            SettingsRemove(_applicationtest);
            UsersGroupsRemove();
            UsersGroupsAdd();
            SettingsAdd();

            controller = new ABSettingsController(_injector);

            response = controller.Get(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPISettingsController.GetRequest()
            {
                application = _application,
                module = _applicationModule1,
                setting = _applicationModule1Setting1
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPISettingsController.GetResponse>(response.Content.ReadAsStringAsync().Result)).value, Is.EqualTo("test"));

            response = controller.Get(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPISettingsController.GetRequest()
            {
                module = _applicationModule1,
                setting = _applicationModule1Setting1
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPISettingsController.GetResponse>(response.Content.ReadAsStringAsync().Result)).value, Is.EqualTo("test"));

            response = controller.Get(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPISettingsController.GetRequest()
            {
                module = _applicationModule1,
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            response = controller.Get(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPISettingsController.GetRequest()
            {
                setting = _applicationModule1Setting1
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            response = controller.Get(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPISettingsController.GetRequest()
            {
                application = _application,
                module = _applicationModule1,
                setting = "invalid settings"
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            response = controller.Get(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPISettingsController.GetRequest()
            {
                module = "invalid module",
                setting = _applicationModule1Setting1
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            //do login
            Login();

            controller = new ABSettingsController(_injector);

            response = controller.Get(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPISettingsController.GetRequest()
            {
                application = _application,
                module = _applicationModule1,
                setting = _applicationModule1Setting1
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPISettingsController.GetResponse>(response.Content.ReadAsStringAsync().Result)).value, Is.EqualTo("test2"));

            SettingsRemove(_application);
            SettingsRemove(_applicationtest);
            UsersGroupsRemove();
        }
        
        [Test]
        public void ABAPISettings_Post()
        {
            SetDefaultInjector();
            Logout();

            if (!_injector.IsSettingsEnabled)
                return;

            HttpResponseMessage response = null;
            ABSettingsController controller = null;

            //not logged in
            SettingsRemove(_application);
            SettingsRemove(_applicationtest);
            UsersGroupsRemove();
            UsersGroupsAdd();
            SettingsAdd();
            SetDefaultInjector();

            controller = new ABSettingsController(_injector);

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPISettingsController.PostRequest()
            {
                application = _application,
                module = _applicationModule1,
                setting = _applicationModule1Setting1,
                value = "test3"
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));

            //do login
            Login();

            controller = new ABSettingsController(_injector);

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPISettingsController.PostRequest()
            {
                application = _application,
                module = _applicationModule1,
                setting = _applicationModule1Setting1,
                value = "test3"
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            response = controller.Get(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPISettingsController.GetRequest()
            {
                application = _application,
                module = _applicationModule1,
                setting = _applicationModule1Setting1
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That((new JavaScriptSerializer().Deserialize<ABAPISettingsController.GetResponse>(response.Content.ReadAsStringAsync().Result)).value, Is.EqualTo("test3"));
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPISettingsController.PostRequest()
            {
                application = _application,
                module = _applicationModule1,
                setting = _applicationModule1Setting1,
                value = "test2" //refresh old value
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPISettingsController.PostRequest()
            {
                module = _applicationModule1,
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPISettingsController.PostRequest()
            {
                setting = _applicationModule1Setting1
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPISettingsController.PostRequest()
            {
                application = _application,
                module = _applicationModule1,
                setting = "invalid settings"
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABAPISettingsController.PostRequest()
            {
                module = "invalid module",
                setting = _applicationModule1Setting1
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            SettingsRemove(_application);
            SettingsRemove(_applicationtest);
            UsersGroupsRemove();
        }
    }
}
