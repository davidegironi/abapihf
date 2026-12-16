using AB.Data.Model;
using System;
#if NETFRAMEWORK
using AB.APIHFSample.Model.Entity;
#else
using AB.APIHFSample.Model.Entity.Context;
#endif

namespace AB.APIHFSample.Model
{
    public class ABAPIHFSampleLoggedModel : GenericDataLoggedModel
    {
        // Logged Repositories
        public Table3Repository Table3 { get; private set; }

        // Repositories
        public Table1Repository Table1 { get; private set; }
        public Table2Repository Table2 { get; private set; }

        /// <summary>
        /// Initialize the model
        /// </summary>
        /// <param name="loadExtCalls"></param>
        /// <param name="loggerEnabled"></param>
        /// <param name="loggerSQLConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="exprirationdays"></param>
        /// <param name="loggedrecordsexpiresonremove"></param>
        public ABAPIHFSampleLoggedModel(bool loadExtCalls, bool loggerEnabled, string loggerSQLConnectionString, string username, string application, string module, Nullable<int> exprirationdays, bool loggedrecordsexpiresonremove)
            : base()
        {
            Type contextType = typeof(abapihftestContext);
            object[] contextParameters = null;

            Initialize(loadExtCalls, contextType, contextParameters, loggerEnabled, loggerSQLConnectionString, username, application, module, exprirationdays, loggedrecordsexpiresonremove);
        }
    }
}
