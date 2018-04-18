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
            Assert.IsTrue(_model.UserCache.Remove("usertestxxx"));
            Assert.That(_model.UserCache.Find("usertestxxx"), Is.EqualTo(null));
            Assert.IsTrue(_model.UserCache.Add(new ABAPIHFUserCache()
            {
                expirationdate = null,
                username = "usertestxxx",
                userinfo = null,
                permissions = null,
                permissionsrefreshdate = null
            }));
            Assert.That(_model.UserCache.Find("usertestxxx").username, Is.EqualTo("usertestxxx"));
            Assert.That(_model.UserCache.Find("usertestxxx").permissions, Is.EqualTo(null));
            Assert.IsTrue(_model.UserCache.Upsert("usertestxxx", new ABAPIHFUserCache()
            {
                expirationdate = new DateTime(2016, 10, 10),
                username = "usertestxxx",
                userinfo = null,
                permissions = null,
                permissionsrefreshdate = null
            }));
            Assert.That(_model.UserCache.Find("usertestxxx").expirationdate.Value.Year, Is.EqualTo(2016));
            Assert.IsTrue(_model.UserCache.Upsert("usertestxxx", new ABAPIHFUserCache()
            {
                expirationdate = DateTime.Now.AddYears(1),
                username = "usertestxxx",
                userinfo = null,
                permissions = null,
                permissionsrefreshdate = null
            }));
            Assert.IsTrue(_model.UserCache.Purge());
            Assert.That(_model.UserCache.Find("usertestxxx"), Is.Not.EqualTo(null));
            Assert.IsTrue(_model.UserCache.Upsert("usertestxxx", new ABAPIHFUserCache()
            {
                expirationdate = DateTime.Now.AddYears(-1),
                username = "usertestxxx",
                userinfo = null,
                permissions = null,
                permissionsrefreshdate = null
            }));
            Assert.IsTrue(_model.UserCache.Purge());
            Assert.That(_model.UserCache.Find("usertestxxx"), Is.EqualTo(null));
        }
    }
}
