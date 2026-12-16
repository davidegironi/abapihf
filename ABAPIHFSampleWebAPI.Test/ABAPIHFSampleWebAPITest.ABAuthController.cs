using AB.API.HF;
using AB.API.HF.Controllers;
using AB.APIHFSample.WebAPI.Controllers;
using NUnit.Framework;
using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Threading;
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
        public void ABAuthController_RefreshLoginToken()
        {
            SetDefaultInjector(true);
            LogoutSample();

            HttpResponseMessage response = null;

            ABAuthController controller = null;

            string tokenusername = null;
            ABAPIJsonWebToken apiToken = new ABAPIJsonWebToken(
                ConfigurationManager.AppSettings["tokenSecret"].ToString(),
                application.GetName().Name,
                ConfigurationManager.AppSettings["tokenAudience"].ToString(),
                (!String.IsNullOrEmpty(ConfigurationManager.AppSettings["tokenExpiresdays"].ToString()) ? (Nullable<int>)Convert.ToInt16(ConfigurationManager.AppSettings["tokenExpiresdays"].ToString()) : null));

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

            //check if can not refresh login token
            controller.CanRefreshLoginTokenExpiresdays = false;
            response = controller.Put(ABAPIHttpHelper.BuildHttpRequestMessage(),
                new ABAPIAuthController.PutRequest()
                {
                    expiresdays = 0
                });
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));

            //do the first refresh
            controller.CanRefreshLoginTokenExpiresdays = true;
            response = controller.Put(ABAPIHttpHelper.BuildHttpRequestMessage(),
                new ABAPIAuthController.PutRequest()
                {
                    expiresdays = 0
                });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            string token2 = (new JavaScriptSerializer().Deserialize<ABAPIAuthController.PutResponse>(response.Content.ReadAsStringAsync().Result)).token;
            Thread.Sleep(2000);
            Assert.That(apiToken.ValidateToken(token2, ref tokenusername), Is.EqualTo(false));
            Assert.That("testuser", Is.Not.EqualTo(tokenusername));

            //do the second refresh
            controller.CanRefreshLoginTokenExpiresdays = true;
            response = controller.Put(ABAPIHttpHelper.BuildHttpRequestMessage(),
                new ABAPIAuthController.PutRequest()
                {
                    expiresdays = 60
                });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            string token3 = (new JavaScriptSerializer().Deserialize<ABAPIAuthController.PutResponse>(response.Content.ReadAsStringAsync().Result)).token;
            Assert.That(apiToken.ValidateToken(token3, ref tokenusername), Is.EqualTo(true));
            Assert.That("testuser", Is.EqualTo(tokenusername));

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
