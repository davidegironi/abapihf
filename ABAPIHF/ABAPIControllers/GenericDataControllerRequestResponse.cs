#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Logger.Objects;
using System;

namespace AB.API.HF
{
    public class GenericDataControllerRequestResponse<T>
        where T : class
    {
        /// <summary>
        /// Post List request
        /// </summary>
        public class PostListRequest
        {
            public class OrderBy
            {
                public enum Order { A, D };
                public Order order { get; set; }
                public string selector { get; set; }
            }

            public string[] expressionstring = null;
            public OrderBy[] orderby = null;
            public Nullable<int> skip = null;
            public Nullable<int> take = null;
        }

        /// <summary>
        /// Post Find request
        /// </summary>
        public class PostFindRequest
        {
            public object[] keys { get; set; }
        }

        /// <summary>
        /// Post GetLogs request
        /// </summary>
        public class PostGetLogsRequest
        {
            public object[] keys { get; set; }
        }

        /// <summary>
        /// Post CanAdd request
        /// </summary>
        public class PostCanAddRequest
        {
            public T item { get; set; }
        }

        /// <summary>
        /// Post CanUpdate request
        /// </summary>
        public class PostCanUpdateRequest
        {
            public object[] keys { get; set; }
            public T item { get; set; }
        }

        /// <summary>
        /// Post CanRemove request
        /// </summary>
        public class PostCanRemoveRequest
        {
            public object[] keys { get; set; }
        }

        /// <summary>
        /// Post Add request
        /// </summary>
        public class PostAddRequest
        {
            public T item { get; set; }
        }

        /// <summary>
        /// Post Update request
        /// </summary>
        public class PostUpdateRequest
        {
            public object[] keys { get; set; }
            public T item { get; set; }
            public T previousitem { get; set; }
        }

        /// <summary>
        /// Post Remove request
        /// </summary>
        public class PostRemoveRequest
        {
            public object[] keys { get; set; }
        }

        /// <summary>
        /// Post List response
        /// </summary>
        public class PostListResponse
        {
            public T[] items { get; set; }
        }

        /// <summary>
        /// Post Find response
        /// </summary>
        public class PostFindResponse
        {
            public T item { get; set; }
        }

        /// <summary>
        /// Post GetLogs response
        /// </summary>
        public class PostGetLogsResponse
        {
            public LoggerSQL[] loggersql { get; set; }
        }

        /// <summary>
        /// Post CanAdd response
        /// </summary>
        public class PostCanAddResponse
        {
            public bool canadd { get; set; }
        }

        /// <summary>
        /// Post CanUpdate response
        /// </summary>
        public class PostCanUpdateResponse
        {
            public bool canupdate { get; set; }
        }

        /// <summary>
        /// Post CanRemove response
        /// </summary>
        public class PostCanRemoveResponse
        {
            public bool canremove { get; set; }
        }

        /// <summary>
        /// Post Add response
        /// </summary>
        public class PostAddResponse
        {
            public bool added { get; set; }
            public object[] keys { get; set; }
        }

        /// <summary>
        /// Post Update response
        /// </summary>
        public class PostUpdateResponse
        {
            public bool updated { get; set; }
        }

        /// <summary>
        /// Post Remove response
        /// </summary>
        public class PostRemoveResponse
        {
            public bool removed { get; set; }
        }
    }
}