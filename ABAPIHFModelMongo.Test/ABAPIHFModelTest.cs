using NUnit.Framework;
using System.Configuration;

namespace AB.API.HF.Test
{
    [TestFixture]
    public partial class ABAPIHFModelTest
    {
        private IABAPIHFModel _model = null;

        public ABAPIHFModelTest()
        {
            _model = new ABAPIHFModelMongo(ConfigurationManager.AppSettings["apiModelConnectionString"]);
        }
    }
}
