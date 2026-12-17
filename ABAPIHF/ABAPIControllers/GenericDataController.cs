#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.API.HF.ABAPIHelpers;
using AB.Data.Model;
using AB.Data.Model.Helpers;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http;
using System.Reflection;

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
        internal IGenericDataRepository<T, M> _dataRepository = null;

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

        /// <summary>
        /// List items
        /// </summary>
        /// <param name="request"></param>
        /// <param name="listrequest"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("list")]
        public virtual HttpResponseMessage List(HttpRequestMessage request, GenericDataControllerRequestResponse<T>.PostListRequest listrequest)
        {
            string[] errors = new string[] { };

            //check login
            if (!APIAgent.IsLogin(authToken))
                return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.NotLoggedIn });

            //permission check
            if (!CheckPermission(GenericController.Permissions.Update.ToString()))
                APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.PermissionDenied });

            //check repository
            if (_dataRepository == null)
                return APIResponder.WriteInternalServerError(request, new string[] { ABAPIAgentMessages.InvalidRepository });

            //check input
            if (listrequest == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ListErrorInvalidInput });

            //build search expression
            Expression<Func<T, bool>> expression = ABPredicateBuilder.True<T>();
            if (listrequest.expressionstring != null)
            {
                foreach (string expressionstring in listrequest.expressionstring)
                {
                    if (!String.IsNullOrEmpty(expressionstring))
                    {
                        Expression<Func<T, bool>> expressionpart = ABAPIDataExpressionHelper.EvalExpression<T>(expressionstring);
                        if (expressionpart == null)
                            return APIResponder.WriteBadRequest(request, new string[] { String.Format(ABAPIAgentMessages.ListErrorInvalidExpression, expressionstring) });
                        expression = expression.And(expressionpart);
                    }
                }
            }
            //build order expression
            IGenericDataOrder<T> order = null;
            if (listrequest.orderby != null)
            {
                order = ABAPIDataExpressionHelper.EvalOrder<T, M>(_dataRepository, listrequest.orderby);
                if (order == null)
                {
                    errors = errors.Concat(new string[] { ABAPIAgentMessages.ListErrorInvalidOrder }).ToArray();

                    return APIResponder.WriteBadRequest(request, errors);
                }
            }
            //perform list
            List<T> ret = new List<T>();
            try
            {
                ret = _dataRepository.List(expression, order, listrequest.skip, listrequest.take).ToList();
            }
            catch (Exception ex)
            {
                errors = errors.Concat(new string[] { ABAPIAgentMessages.ListErrorUnknown + " " + ex.StackTrace }).ToArray();

                return APIResponder.WriteBadRequest(request, errors);
            }

            //write response
            return APIResponder.WriteOK(request, new GenericDataControllerRequestResponse<T>.PostListResponse()
            {
                items = ret.ToArray()
            });
        }

        /// <summary>
        /// Find an item
        /// </summary>
        /// <param name="request"></param>
        /// <param name="findrequest"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("find")]
        public virtual HttpResponseMessage Find(HttpRequestMessage request, GenericDataControllerRequestResponse<T>.PostFindRequest findrequest)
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
            if (findrequest == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.FindErrorInvalidInput });
            if (findrequest.keys == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.FindErrorInvalidKeys });

            //load item
            T found = null;
            try
            {
                found = (T)_dataRepository.Find(findrequest.keys);
            }
            catch { }
            if (found == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.CanNotLoadEntity });

            //write response
            return APIResponder.WriteOK(request, new GenericDataControllerRequestResponse<T>.PostFindResponse()
            {
                item = found
            });
        }

        /// <summary>
        /// Can Add an item
        /// </summary>
        /// <param name="request"></param>
        /// <param name="canaddrequest"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("canadd")]
        public virtual HttpResponseMessage CanAdd(HttpRequestMessage request, GenericDataControllerRequestResponse<T>.PostCanAddRequest canaddrequest)
        {
            string[] errors = new string[] { };

            Type t = typeof(T);

            //check login
            if (!APIAgent.IsLogin(authToken))
                return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.NotLoggedIn });

            //permission check
            if (!CheckPermission(GenericController.Permissions.Update.ToString()))
                APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.PermissionDenied });

            //check repository
            if (_dataRepository == null)
                return APIResponder.WriteInternalServerError(request, new string[] { ABAPIAgentMessages.InvalidRepository });

            //check input
            if (canaddrequest == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.CanAddErrorInvalidInput });
            if (canaddrequest.item == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.CanAddErrorInvalidItem });

            //validate item
            List<ValidationResult> validationResults = new List<ValidationResult>();
            if (!Validator.TryValidateObject(canaddrequest.item, new ValidationContext(canaddrequest.item), validationResults, true))
                return APIResponder.WriteBadRequest(request, validationResults.Select(result => result.ErrorMessage).ToArray());

            //check can add an item
            string[] errorst = new string[] { };
            if (_dataRepository.CanAdd(ref errorst, canaddrequest.item))
            {
                return APIResponder.WriteOK(request, new GenericDataControllerRequestResponse<T>.PostCanAddResponse()
                {
                    canadd = true
                });
            }
            else
            {
                if (errorst.Length > 0)
                    errors = errors.Concat(errorst).ToArray();
                else
                    errors = errors.Concat(new string[] { ABAPIAgentMessages.CanAddErrorUnknown }).ToArray();

                return APIResponder.WriteBadRequest(request, errors);
            }
        }

        /// <summary>
        /// Can Update an item
        /// </summary>
        /// <param name="request"></param>
        /// <param name="canupdaterequest"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("canupdate")]
        public virtual HttpResponseMessage CanUpdate(HttpRequestMessage request, GenericDataControllerRequestResponse<T>.PostCanUpdateRequest canupdaterequest)
        {
            string[] errors = new string[] { };

            Type t = typeof(T);

            //check login
            if (!APIAgent.IsLogin(authToken))
                return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.NotLoggedIn });

            //permission check
            if (!CheckPermission(GenericController.Permissions.Update.ToString()))
                APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.PermissionDenied });

            //check repository
            if (_dataRepository == null)
                return APIResponder.WriteInternalServerError(request, new string[] { ABAPIAgentMessages.InvalidRepository });

            //check input
            if (canupdaterequest == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.CanUpdateErrorInvalidInput });
            if (canupdaterequest.keys == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.CanUpdateErrorInvalidKeys });
            if (canupdaterequest.item == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.CanUpdateErrorInvalidItem });

            //load item
            T found = null;
            try
            {
                found = (T)_dataRepository.Find(canupdaterequest.keys);
            }
            catch { }
            if (found == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.CanNotLoadEntity });

            //set found values
            IDictionary<string, object> propertyValues = _dataRepository.Helper.GetPropertyValues(canupdaterequest.item);
            foreach (KeyValuePair<string, object> entry in propertyValues)
            {
                PropertyInfo property = t.GetProperty(entry.Key);
                property.SetValue(found, property.GetValue(canupdaterequest.item, null), null);
            }

            //check can update an item
            string[] errorst = new string[] { };
            if (_dataRepository.CanUpdate(ref errorst, found))
                return APIResponder.WriteOK(request, new GenericDataControllerRequestResponse<T>.PostCanUpdateResponse()
                {
                    canupdate = true
                });
            else
            {
                if (errorst.Length > 0)
                    errors = errors.Concat(errorst).ToArray();
                else
                    errors = errors.Concat(new string[] { ABAPIAgentMessages.CanUpdateErrorUnknown }).ToArray();

                return APIResponder.WriteBadRequest(request, errors);
            }
        }

        /// <summary>
        /// Can Remove an item
        /// </summary>
        /// <param name="request"></param>
        /// <param name="canremoverequest"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("canremove")]
        public virtual HttpResponseMessage CanRemove(HttpRequestMessage request, GenericDataControllerRequestResponse<T>.PostCanRemoveRequest canremoverequest)
        {
            string[] errors = new string[] { };

            Type t = typeof(T);

            //check login
            if (!APIAgent.IsLogin(authToken))
                return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.NotLoggedIn });

            //permission check
            if (!CheckPermission(GenericController.Permissions.Update.ToString()))
                APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.PermissionDenied });

            //check repository
            if (_dataRepository == null)
                return APIResponder.WriteInternalServerError(request, new string[] { ABAPIAgentMessages.InvalidRepository });

            //check input
            if (canremoverequest == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.CanRemoveErrorInvalidInput });
            if (canremoverequest.keys == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.CanRemoveErrorInvalidKeys });

            //load item
            T found = null;
            try
            {
                found = (T)_dataRepository.Find(canremoverequest.keys);
            }
            catch { }
            if (found == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.CanNotLoadEntity });

            //check can remove an item
            string[] errorst = new string[] { };
            if (_dataRepository.CanRemove(ref errorst, found))
                return APIResponder.WriteOK(request, new GenericDataControllerRequestResponse<T>.PostCanRemoveResponse()
                {
                    canremove = true
                });
            else
            {
                if (errorst.Length > 0)
                    errors = errors.Concat(errorst).ToArray();
                else
                    errors = errors.Concat(new string[] { ABAPIAgentMessages.CanRemoveErrorUnknown }).ToArray();

                return APIResponder.WriteBadRequest(request, errors);
            }
        }

        /// <summary>
        /// Add an item
        /// </summary>
        /// <param name="request"></param>
        /// <param name="addrequest"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("add")]
        public virtual HttpResponseMessage Add(HttpRequestMessage request, GenericDataControllerRequestResponse<T>.PostAddRequest addrequest)
        {
            string[] errors = new string[] { };

            Type t = typeof(T);

            //check login
            if (!APIAgent.IsLogin(authToken))
                return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.NotLoggedIn });

            //permission check
            if (!CheckPermission(GenericController.Permissions.Update.ToString()))
                APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.PermissionDenied });

            //check repository
            if (_dataRepository == null)
                return APIResponder.WriteInternalServerError(request, new string[] { ABAPIAgentMessages.InvalidRepository });

            //check input
            if (addrequest == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.AddErrorInvalidInput });
            if (addrequest.item == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.AddErrorInvalidItem });

            //try to add an item
            string exceptionStackTrace = null;
            string[] errorst = new string[] { };
            if (Add(ref errorst, ref exceptionStackTrace, addrequest.item))
            {
                object[] selectedKeys = new object[] { };
                try
                {
                    //get keys and load item
                    IDictionary<string, object> keyPairs = _dataRepository.Helper.GetKeyPairs(addrequest.item);
                    foreach (KeyValuePair<string, object> entry in keyPairs)
                    {
                        PropertyInfo property = t.GetProperty(entry.Key);
                        selectedKeys = selectedKeys.Concat(new object[] { property.GetValue(addrequest.item, null) }).ToArray();
                    }
                }
                catch { }

                //write out response
                return APIResponder.WriteOK(request, new GenericDataControllerRequestResponse<T>.PostAddResponse()
                {
                    added = true,
                    keys = selectedKeys
                });
            }
            else
            {
                if (errorst.Length > 0)
                    errors = errors.Concat(errorst).ToArray();
                else if (!String.IsNullOrEmpty(exceptionStackTrace))
                    errors = errors.Concat(new string[] { exceptionStackTrace }).ToArray();
                else
                    errors = errors.Concat(new string[] { ABAPIAgentMessages.AddErrorUnknown }).ToArray();

                return APIResponder.WriteBadRequest(request, errors);
            }
        }

        /// <summary>
        /// Update an item
        /// </summary>
        /// <param name="request"></param>
        /// <param name="updaterequest"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("update")]
        public virtual HttpResponseMessage Update(HttpRequestMessage request, GenericDataControllerRequestResponse<T>.PostUpdateRequest updaterequest)
        {
            string[] errors = new string[] { };

            Type t = typeof(T);

            //check login
            if (!APIAgent.IsLogin(authToken))
                return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.NotLoggedIn });

            //permission check
            if (!CheckPermission(GenericController.Permissions.Update.ToString()))
                APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.PermissionDenied });

            //check repository
            if (_dataRepository == null)
                return APIResponder.WriteInternalServerError(request, new string[] { ABAPIAgentMessages.InvalidRepository });

            //check input
            if (updaterequest == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.UpdateErrorInvalidInput });
            if (updaterequest.keys == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.UpdateErrorInvalidKeys });
            if (updaterequest.item == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.UpdateErrorInvalidItem });

            //load item
            T found = null;
            try
            {
                found = (T)_dataRepository.Find(updaterequest.keys);
            }
            catch { }
            if (found == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.CanNotLoadEntity });

            //check concurrency differences
            IDictionary<string, object> valesChanged = new Dictionary<string, object>();
            if (updaterequest.previousitem != null)
            {
                IDictionary<string, object> originalDbPropertyValues = _dataRepository.Helper.GetPropertyValues((T)updaterequest.previousitem);
                if (_dataRepository.Helper.ArePropertyValuesChanged((T)updaterequest.item, originalDbPropertyValues))
                {
                    IDictionary<string, object> actualDbPropertyValues = _dataRepository.Helper.GetPropertyValues((T)updaterequest.item);
                    Dictionary<string, object> ret = new Dictionary<string, object>();
                    foreach (KeyValuePair<string, object> entry in actualDbPropertyValues)
                    {
                        if (!valesChanged.ContainsKey(entry.Key) && originalDbPropertyValues.ContainsKey(entry.Key))
                        {
                            if (actualDbPropertyValues[entry.Key].ToString() != originalDbPropertyValues[entry.Key].ToString())
                            {
                                valesChanged.Add(entry.Key, originalDbPropertyValues[entry.Key]);
                            }
                        }
                    }
                    return APIResponder.WriteConflict(request, new string[] { ABAPIAgentMessages.UpdateWarningConcurrency, JsonConvert.SerializeObject(valesChanged) });
                }
            }

            //set found values
            IDictionary<string, object> propertyValues = _dataRepository.Helper.GetPropertyValues(updaterequest.item);
            foreach (KeyValuePair<string, object> entry in propertyValues)
            {
                PropertyInfo property = t.GetProperty(entry.Key);
                property.SetValue(found, property.GetValue(updaterequest.item, null), null);
            }

            //try to udpate an item
            string exceptionStackTrace = null;
            string[] errorst = new string[] { };
            if (Update(ref errorst, ref exceptionStackTrace, found))
                return APIResponder.WriteOK(request, new GenericDataControllerRequestResponse<T>.PostUpdateResponse()
                {
                    updated = true
                });
            else
            {
                if (errorst.Length > 0)
                    errors = errors.Concat(errorst).ToArray();
                else if (!String.IsNullOrEmpty(exceptionStackTrace))
                    errors = errors.Concat(new string[] { exceptionStackTrace }).ToArray();
                else
                    errors = errors.Concat(new string[] { ABAPIAgentMessages.UpdateErrorUnknown }).ToArray();

                return APIResponder.WriteBadRequest(request, errors);
            }
        }

        /// <summary>
        /// Remove an item
        /// </summary>
        /// <param name="request"></param>
        /// <param name="removerequest"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("remove")]
        public virtual HttpResponseMessage Remove(HttpRequestMessage request, GenericDataControllerRequestResponse<T>.PostRemoveRequest removerequest)
        {
            string[] errors = new string[] { };

            Type t = typeof(T);

            //check login
            if (!APIAgent.IsLogin(authToken))
                return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.NotLoggedIn });

            //permission check
            if (!CheckPermission(GenericController.Permissions.Update.ToString()))
                APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.PermissionDenied });

            //check repository
            if (_dataRepository == null)
                return APIResponder.WriteInternalServerError(request, new string[] { ABAPIAgentMessages.InvalidRepository });

            //check input
            if (removerequest == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.RemoveErrorInvalidInput });
            if (removerequest.keys == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.RemoveErrorInvalidKeys });

            //load item
            T found = null;
            try
            {
                found = (T)_dataRepository.Find(removerequest.keys);
            }
            catch { }
            if (found == null)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.CanNotLoadEntity });

            //try to remove an item
            string exceptionStackTrace = null;
            string[] errorst = new string[] { };
            if (Remove(ref errorst, ref exceptionStackTrace, found))
                return APIResponder.WriteOK(request, new GenericDataControllerRequestResponse<T>.PostRemoveResponse()
                {
                    removed = true
                });
            else
            {
                if (errorst.Length > 0)
                    errors = errors.Concat(errorst).ToArray();
                else if (!String.IsNullOrEmpty(exceptionStackTrace))
                    errors = errors.Concat(new string[] { exceptionStackTrace }).ToArray();
                else
                    errors = errors.Concat(new string[] { ABAPIAgentMessages.RemoveErrorUnknown }).ToArray();

                return APIResponder.WriteBadRequest(request, errors);
            }
        }

        /// <summary>
        /// Perform an add
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public virtual bool Add(ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            return _dataRepository.Add(ref errors, ref exceptionTrace, items);
        }

        /// <summary>
        /// Perform an update
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public virtual bool Update(ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            return _dataRepository.Update(ref errors, ref exceptionTrace, items);
        }

        /// <summary>
        /// Perform a remove
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public virtual bool Remove(ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            return _dataRepository.Remove(ref errors, ref exceptionTrace, items);
        }
    }
}