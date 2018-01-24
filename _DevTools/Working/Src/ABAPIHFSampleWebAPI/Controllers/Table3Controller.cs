using AB.API.HF;
using AB.APIHFSample.Model;
using AB.APIHFSample.Model.Entity;

namespace AB.APIHFSample.WebAPI.Controllers
{
    public class Table3Controller : GenericDataLoggedController<table3, ABAPIHFSampleLoggedModel, Table3Repository>
    {
        public Table3Controller(IABAPIControllerInjector injector)
            : base(injector)
        { }
    }
}