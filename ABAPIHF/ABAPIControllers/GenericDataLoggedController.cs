#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;
using AB.Logger.Objects;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;

namespace AB.API.HF
{
    public class GenericDataLoggedController<T, M, R> : GenericDataController<T, M, R>, IGenericDataLoggedController<T, M, R>
        where T : class
        where M : class
        where R : IGenericDataLoggedRepository<T, M>
    {
        /// <summary>
        /// Reference repository
        /// </summary>
        private IGenericDataLoggedRepository<T, M> _dataLoggedRepository = null;

        /// <summary>
        /// Reference dataModel
        /// </summary>
        private GenericDataLoggedModel _dataLoggedModel { get; set; }

        /// <summary>
        /// Check if logger is enabled
        /// </summary>
        public bool IsLoggerEnabled
        {
            get
            {
                return _loggerEnabled;
            }
            set
            {
                _loggerEnabled = value;
            }
        }

        /// <summary>
        /// Logger enabler
        /// </summary>
        private bool _loggerEnabled = true;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="injector"></param>
        public GenericDataLoggedController(IABAPIControllerInjector injector)
            : base(injector)
        {
            if (InjObjects != null)
            {
                try
                {
                    if (InjObjects.ContainsKey(typeof(M).Name))
                        this._dataLoggedModel = InjObjects[typeof(M).Name] as GenericDataLoggedModel;
                }
                catch { }
            }

            if (_dataLoggedModel != null)
            {
                //set repository
                string repositoryName = typeof(R).Name;
                foreach (PropertyInfo prop in _dataLoggedModel.GetType().GetProperties())
                {
                    if (prop.PropertyType.Name == repositoryName)
                    {
                        _dataLoggedRepository = (IGenericDataLoggedRepository<T, M>)prop.GetValue(_dataLoggedModel, null);
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// GetLogs for an item
        /// </summary>
        /// <param name="request"></param>
        /// <param name="getlogsrequest"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("getlogs")]
        public virtual HttpResponseMessage GetLogs(HttpRequestMessage request, GenericDataControllerRequestResponse<T>.PostGetLogsRequest getlogsrequest)
        {
            string[] errors = new string[] { };

            //check login
            if (!APIAgent.IsLogin(authToken))
                return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.NotLoggedIn });

            //permission check
            if (!CheckPermission(GenericController.Permissions.View.ToString()))
                APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.PermissionDenied });

            //check repository
            if (_dataRepository == null)
                return APIResponder.WriteInternalServerError(request, new string[] { ABAPIAgentMessages.InvalidRepository });

            //check input
            if (getlogsrequest == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.GetLogsErrorInvalidInput });
            if (getlogsrequest.keys == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.GetLogsErrorInvalidKeys });

            //load item
            T found = null;
            try
            {
                found = (T)_dataRepository.Find(getlogsrequest.keys);
            }
            catch { }
            if (found == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.CanNotLoadEntity });

            //get logs
            try
            {
                List<IDictionary<string, object>> itemsl = new List<IDictionary<string, object>>();
                LoggerSQL[] loggersql = _dataLoggedRepository.GetLogs(found).ToArray();
                return APIResponder.WriteOK(request, new GenericDataControllerRequestResponse<T>.PostGetLogsResponse()
                {
                    loggersql = loggersql
                });
            }
            catch
            {
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.GetLogsErrorUnknown });
            }
        }

        /// <summary>
        /// Perform an add
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool Add(ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            return _dataLoggedRepository.Add(IsLoggerEnabled, ref errors, ref exceptionTrace, items);
        }

        /// <summary>
        /// Perform an update
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool Update(ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            return _dataLoggedRepository.Update(IsLoggerEnabled, ref errors, ref exceptionTrace, items);
        }

        /// <summary>
        /// Perform a remove
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool Remove(ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            return _dataLoggedRepository.Remove(IsLoggerEnabled, ref errors, ref exceptionTrace, items);
        }

    }
}