#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;
using System.Collections.Generic;
using System.Net.Http;
using System.Reflection;
using System.Web.Http;

namespace AB.API.HF
{
    public class GenericDataController<T, M, R> : GenericController, IGenericDataController<T, M, R>
        where T : class
        where M : class
        where R : IGenericDataRepository<T, M>
    {
        /// <summary>
        /// Reference repository
        /// </summary>
        private IGenericDataRepository<T, M> _dataRepository = null;

        /// <summary>
        /// Reference dataModel
        /// </summary>
        private GenericDataModel _dataModel { get; set; }

        public GenericDataController(IABAPIControllerInjector injector)
            : base(injector)
        {
            if (InjObjects != null)
            {
                try
                {
                    if (InjObjects.ContainsKey(typeof(M).Name))
                        this._dataModel = InjObjects[typeof(M).Name] as GenericDataModel;
                }
                catch { }
            }

            if (_dataModel != null)
            {
                //set repository
                string repositoryName = typeof(R).Name;
                foreach (PropertyInfo prop in _dataModel.GetType().GetProperties())
                {
                    if (prop.PropertyType.Name == repositoryName)
                    {
                        _dataRepository = (IGenericDataRepository<T, M>)prop.GetValue(_dataModel, null);
                        break;
                    }
                }
            }
        }

        [HttpGet]
        public virtual HttpResponseMessage Get(HttpRequestMessage request)
        {
            if (_dataRepository == null)
                return APIResponder.WriteInternalServerError(request, new string[] { "Invalid repository." });

            if (!IsLogin)
                return APIResponder.WriteForbidden(request, new string[] { "Not logged in." });
            if (!CheckPermission(GenericController.Permissions.View.ToString()))
                return APIResponder.WriteForbidden(request, new string[] { "Can not perform this operation." });

            List<object> ret = new List<object>();

            foreach (T item in _dataRepository.List())
            {
                IDictionary<string, object> propertyValues = _dataRepository.Helper.GetPropertyValues(item);
                ret.Add(propertyValues);
            }

            return APIResponder.WriteOK(request, ret);
        }

    }
}