using NUnit.Framework;
using System;

namespace AB.API.HF.Test
{
    [TestFixture]
    public partial class ABAPIHFModelTest
    {
        [Test]
        public void UserCacheRepository_Test1()
        {
            Assert.That(_model.UserCache.Remove("usertestxxx"), Is.EqualTo(true));
            Assert.That(_model.UserCache.Find("usertestxxx"), Is.EqualTo(null));
            Assert.That(_model.UserCache.Add(new ABAPIHFUserCache()
            {
                expirationdate = null,
                username = "usertestxxx",
                userinfo = null,
                permissions = null,
                permissionsrefreshdate = null
            }), Is.EqualTo(true));
            Assert.That(_model.UserCache.Find("usertestxxx").username, Is.EqualTo("usertestxxx"));
            Assert.That(_model.UserCache.Find("usertestxxx").permissions, Is.EqualTo(null));
            Assert.That(_model.UserCache.Upsert("usertestxxx", new ABAPIHFUserCache()
            {
                expirationdate = new DateTime(2016, 10, 10),
                username = "usertestxxx",
                userinfo = null,
                permissions = null,
                permissionsrefreshdate = null
            }), Is.EqualTo(true));
            Assert.That(_model.UserCache.Find("usertestxxx").expirationdate.Value.Year, Is.EqualTo(2016));
            Assert.That(_model.UserCache.Upsert("usertestxxx", new ABAPIHFUserCache()
            {
                expirationdate = DateTime.Now.AddYears(1),
                username = "usertestxxx",
                userinfo = null,
                permissions = null,
                permissionsrefreshdate = null
            }), Is.EqualTo(true));
            Assert.That(_model.UserCache.Purge(), Is.EqualTo(true));
            Assert.That(_model.UserCache.Find("usertestxxx"), Is.Not.EqualTo(null));
            Assert.That(_model.UserCache.Upsert("usertestxxx", new ABAPIHFUserCache()
            {
                expirationdate = DateTime.Now.AddYears(-1),
                username = "usertestxxx",
                userinfo = null,
                permissions = null,
                permissionsrefreshdate = null
            }), Is.EqualTo(true));
            Assert.That(_model.UserCache.Purge(), Is.EqualTo(true));
            Assert.That(_model.UserCache.Find("usertestxxx"), Is.EqualTo(null));
        }
    }
}
