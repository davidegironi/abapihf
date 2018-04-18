#region License
// Copyright (c) 2018 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

namespace AB.API.HF
{
    public class ABAPIHFModelMongo : IABAPIHFModel
    {
        // Repositories
        private IABAPIHFUserCacheRepository _userCache = null;
        public IABAPIHFUserCacheRepository UserCache
        {
            get
            {
                return _userCache;
            }
            set
            {
                _userCache = value;
            }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="connectionString"></param>
        public ABAPIHFModelMongo(string connectionString)
        {
            _userCache = new ABAPIHFUserCacheRepository(connectionString);
        }
    }
}
