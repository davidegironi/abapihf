using AB.Data.Model;
#if NETFRAMEWORK
using AB.APIHFSample.Model.Entity;
#else
using AB.APIHFSample.Model.Entity.Models;
#endif

namespace AB.APIHFSample.Model
{
    public class Table3Repository : GenericDataLoggedRepository<table3, ABAPIHFSampleLoggedModel>
    {
        public Table3Repository() : base() { }
    }
}
