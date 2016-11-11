#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;
using System.Net.Http;

namespace AB.API.HF
{
    public interface IGenericDataController<T, M, R>
        where T : class
        where M : class
        where R : IGenericDataRepository<T, M>
    {
        HttpResponseMessage List(HttpRequestMessage request, GenericDataControllerRequestResponse<T>.PostListRequest listrequest);
        HttpResponseMessage Find(HttpRequestMessage request, GenericDataControllerRequestResponse<T>.PostFindRequest findrequest);
        HttpResponseMessage Add(HttpRequestMessage request, GenericDataControllerRequestResponse<T>.PostAddRequest addrequest);
        HttpResponseMessage Update(HttpRequestMessage request, GenericDataControllerRequestResponse<T>.PostUpdateRequest updaterequest);
        HttpResponseMessage Remove(HttpRequestMessage request, GenericDataControllerRequestResponse<T>.PostRemoveRequest removerequest);
    }
}
