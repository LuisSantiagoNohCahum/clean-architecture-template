using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Course.Profile.Domain
{
    public class Response<TData>
    {
        public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;
        public TData Data { get; set; }
        public bool IsSuccess { get; set; }
        public string[] Errors { get; set; }
    }

    public static class Response
    {
        public static Response<TData> Success<TData>(TData data)
            => new Response<TData>
            {
                StatusCode = HttpStatusCode.OK,
                Data = data,
                IsSuccess = true,
                Errors = []
            };

        public static Response<string> Fail(string message, HttpStatusCode statusCode, params string[] errors)
            => new Response<string>
            {
                Data = message,
                StatusCode = statusCode,
                IsSuccess = false,
                Errors = errors
            };
    }
}
