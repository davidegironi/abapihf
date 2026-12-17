using AB.API.HF;
using AB.APIHFSample.Model;
#if NET472
using AB.APIHFSample.Model.Entity;
#else
using AB.APIHFSample.Model.Entity.Models;
#endif

namespace AB.APIHFSample.WebAPI.Controllers
{
    public class Table3Controller : GenericDataLoggedController<table3, ABAPIHFSampleLoggedModel, Table3Repository>
    {
        public Table3Controller(IABAPIControllerInjector injector)
            : base(injector)
        { }
    }
}