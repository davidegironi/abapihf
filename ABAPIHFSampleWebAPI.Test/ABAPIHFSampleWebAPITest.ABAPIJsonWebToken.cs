using AB.API.HF;
using NUnit.Framework;
using System.Threading;

namespace AB.APIHFSample.WebAPI.Test
{
    [TestFixture]
    public partial class ABAPIHFSampleWebAPITest
    {
        [Test]
        public void ABAPIJsonWebToken_Test()
        {
            string secret = "secretkey829mustbelong";
            string audience = "ABAPIHF";
            string issuer = "ABAPIHF";
            int expiresDay = 60;

            ABAPIJsonWebToken apiToken = null;
            string username = "test";
            string displayname = "test test";
            string token = null;
            string tokenusername = null;

            apiToken = new ABAPIJsonWebToken(secret, issuer, audience, expiresDay);
            token = apiToken.GetToken(username, displayname, null);
            Assert.True(apiToken.ValidateToken(token, ref tokenusername));
            Assert.That(username, Is.EqualTo(tokenusername));
            Assert.False(apiToken.ValidateToken(token + "X", ref tokenusername));
            Assert.That(username, Is.Not.EqualTo(tokenusername));

            apiToken = new ABAPIJsonWebToken(secret, issuer, audience, null);
            token = apiToken.GetToken(username, displayname, null);
            Assert.True(apiToken.ValidateToken(token, ref tokenusername));
            Assert.That(username, Is.EqualTo(tokenusername));

            apiToken = new ABAPIJsonWebToken(secret, issuer, audience, 0);
            token = apiToken.GetToken(username, displayname, null);
            Thread.Sleep(2000);
            Assert.True(apiToken.ValidateToken(token, ref tokenusername));
            Assert.That(username, Is.EqualTo(tokenusername));

            apiToken = new ABAPIJsonWebToken(secret, issuer, audience, expiresDay);
            token = apiToken.GetToken(username, displayname, null);
            Assert.True(apiToken.ValidateToken(token, ref tokenusername));
            Assert.That(username, Is.EqualTo(tokenusername));
            apiToken = new ABAPIJsonWebToken(secret, issuer + "X", audience, expiresDay);
            Assert.False(apiToken.ValidateToken(token, ref tokenusername));
            Assert.That(username, Is.Not.EqualTo(tokenusername));

            apiToken = new ABAPIJsonWebToken(secret, issuer, audience, expiresDay);
            token = apiToken.GetToken(username, displayname, null);
            Assert.True(apiToken.ValidateToken(token, ref tokenusername));
            Assert.That(username, Is.EqualTo(tokenusername));
            apiToken = new ABAPIJsonWebToken(secret, issuer, audience + "X", expiresDay);
            Assert.False(apiToken.ValidateToken(token, ref tokenusername));
            Assert.That(username, Is.Not.EqualTo(tokenusername));

            apiToken = new ABAPIJsonWebToken(secret, issuer, audience, expiresDay);
            token = apiToken.GetToken(username, displayname, null);
            Assert.True(apiToken.ValidateToken(token, ref tokenusername));
            Assert.That(username, Is.EqualTo(tokenusername));
            apiToken = new ABAPIJsonWebToken(secret + "X", issuer, audience, expiresDay);
            Assert.False(apiToken.ValidateToken(token, ref tokenusername));
            Assert.That(username, Is.Not.EqualTo(tokenusername));
        }
    }
}
