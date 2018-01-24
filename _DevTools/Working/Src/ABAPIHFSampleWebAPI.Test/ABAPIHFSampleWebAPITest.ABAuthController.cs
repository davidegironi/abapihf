using AB.API.HF;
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
        public void ABAuthLoginLogoutController_LoginLogout()
        {
            //see ABAuthController_LoginLogout
        }

        [Test]
        public void ABAuthController_LoginLogout()
        {
            SetDefaultInjector(true);
            LogoutSample();

            HttpResponseMessage response = null;

            ABAuthController controller = null;

            controller = new ABAuthController(_injector);
            response = controller.Get(ABAPIHttpHelper.BuildHttpRequestMessage());
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));

            //do login
            _loginToken = LoginSample("testuserinvalid", "123456");
            if (_injector.InjObjects.ContainsKey(ABAPIAgent.ContentHeaderTokenName))
                _injector.InjObjects[ABAPIAgent.ContentHeaderTokenName] = _loginToken;
            else
                _injector.InjObjects.Add(ABAPIAgent.ContentHeaderTokenName, _loginToken);

            controller = new ABAuthController(_injector);
            response = controller.Get(ABAPIHttpHelper.BuildHttpRequestMessage());
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));

            //do login
            _loginToken = LoginSample("testuser", "123456");
            if (_injector.InjObjects.ContainsKey(ABAPIAgent.ContentHeaderTokenName))
                _injector.InjObjects[ABAPIAgent.ContentHeaderTokenName] = _loginToken;
            else
                _injector.InjObjects.Add(ABAPIAgent.ContentHeaderTokenName, _loginToken);

            controller = new ABAuthController(_injector);
            response = controller.Get(ABAPIHttpHelper.BuildHttpRequestMessage());
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            //do logout
            LogoutSample();
            SetDefaultInjector(true);

            controller = new ABAuthController(_injector);
            response = controller.Get(ABAPIHttpHelper.BuildHttpRequestMessage());
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));

            SetDefaultInjector();
        }

        [Test]
        public void ABAuthController_SignUp()
        {
            SetDefaultInjector(true);
            LogoutSample();

            HttpResponseMessage response = null;

            ABAuthSignUpController controller = null;

            controller = new ABAuthSignUpController(_injector);
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(),
                new JavaScriptSerializer().Serialize(new
                {
                    username = "invalid",
                    password = "123456"
                }));
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));

            //do login
            _loginToken = LoginSample("testuser", "123456");
            if (_injector.InjObjects.ContainsKey(ABAPIAgent.ContentHeaderTokenName))
                _injector.InjObjects[ABAPIAgent.ContentHeaderTokenName] = _loginToken;
            else
                _injector.InjObjects.Add(ABAPIAgent.ContentHeaderTokenName, _loginToken);

            controller = new ABAuthSignUpController(_injector);
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(),
                new JavaScriptSerializer().Serialize(new
                {
                    username = "testuser",
                    password = "123456"
                }));
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));

            //do logout
            LogoutSample();
            SetDefaultInjector(true);

            controller = new ABAuthSignUpController(_injector);
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(),
                new JavaScriptSerializer().Serialize(new
                {
                    username = "testuser",
                    password = "123456"
                }));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            SetDefaultInjector();
        }

        [Test]
        public void ABAuthController_SignOut()
        {
            SetDefaultInjector(true);
            LogoutSample();

            HttpResponseMessage response = null;

            ABAuthSignOutController controller = null;

            controller = new ABAuthSignOutController(_injector);
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(),
                new JavaScriptSerializer().Serialize(new
                {
                    username = "invalid",
                    password = "123456"
                }));
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));

            controller = new ABAuthSignOutController(_injector);
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(),
                new JavaScriptSerializer().Serialize(new
                {
                    username = "testuser",
                    password = "123456"
                }));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));

            //do login
            _loginToken = LoginSample("testuser", "123456");
            if (_injector.InjObjects.ContainsKey(ABAPIAgent.ContentHeaderTokenName))
                _injector.InjObjects[ABAPIAgent.ContentHeaderTokenName] = _loginToken;
            else
                _injector.InjObjects.Add(ABAPIAgent.ContentHeaderTokenName, _loginToken);

            controller = new ABAuthSignOutController(_injector);
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(),
                new JavaScriptSerializer().Serialize(new
                {
                    username = "invalid testuser",
                    password = "123456"
                }));
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));

            controller = new ABAuthSignOutController(_injector);
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(),
                new JavaScriptSerializer().Serialize(new
                {
                    username = "testuser",
                    password = "123456"
                }));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            SetDefaultInjector();
        }

        [Test]
        public void ABAuthController_Restore()
        {
            SetDefaultInjector(true);
            LogoutSample();

            HttpResponseMessage response = null;

            ABAuthRestoreController controller = null;

            controller = new ABAuthRestoreController(_injector);
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(),
                new JavaScriptSerializer().Serialize(new
                {
                    parameterKey = "password",
                    password = "123456"
                }));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            //do login
            _loginToken = LoginSample("testuser", "123456");
            if (_injector.InjObjects.ContainsKey(ABAPIAgent.ContentHeaderTokenName))
                _injector.InjObjects[ABAPIAgent.ContentHeaderTokenName] = _loginToken;
            else
                _injector.InjObjects.Add(ABAPIAgent.ContentHeaderTokenName, _loginToken);

            controller = new ABAuthRestoreController(_injector);
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(),
                 new JavaScriptSerializer().Serialize(new
                 {
                     parameterKey = "password",
                     password = "123456"
                 }));
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));

            //do logout
            LogoutSample();
            SetDefaultInjector(true);

            controller = new ABAuthRestoreController(_injector);
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(),
                 new JavaScriptSerializer().Serialize(new
                 {
                     parameterKey = "password invalid",
                     password = "123456"
                 }));
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));

            controller = new ABAuthRestoreController(_injector);
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(),
                 new JavaScriptSerializer().Serialize(new
                 {
                     parameterKey = "password",
                     password = "123456"
                 }));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            SetDefaultInjector();
        }

        [Test]
        public void ABAuthController_Change()
        {
            SetDefaultInjector(true);
            LogoutSample();

            HttpResponseMessage response = null;

            ABAuthChangeController controller = null;

            controller = new ABAuthChangeController(_injector);
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(),
                new JavaScriptSerializer().Serialize(new
                {
                    parameterKey = "password",
                    password = "123456"
                }));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));

            //do login
            _loginToken = LoginSample("testuser", "123456");
            if (_injector.InjObjects.ContainsKey(ABAPIAgent.ContentHeaderTokenName))
                _injector.InjObjects[ABAPIAgent.ContentHeaderTokenName] = _loginToken;
            else
                _injector.InjObjects.Add(ABAPIAgent.ContentHeaderTokenName, _loginToken);

            controller = new ABAuthChangeController(_injector);
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(),
                new JavaScriptSerializer().Serialize(new
                {
                    parameterKey = "invalid password",
                    password = "123456"
                }));
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));

            controller = new ABAuthChangeController(_injector);
            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(),
                new JavaScriptSerializer().Serialize(new
                {
                    parameterKey = "password",
                    password = "123456"
                }));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            SetDefaultInjector();
        }
    }
}
