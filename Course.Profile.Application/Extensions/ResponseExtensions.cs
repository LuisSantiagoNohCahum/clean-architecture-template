using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Profile.Application.Extensions
{
    public static class ResponseExtensions
    {
        public static IResult Send<T>(this Response<T> response, bool sendOnlyData = false)
        { 
            var statusCode = response.StatusCode;
            object data = sendOnlyData ? response.Data : response;
            return statusCode switch
            {
                System.Net.HttpStatusCode.OK => Results.Ok(data),
                System.Net.HttpStatusCode.Created => Results.Created(string.Empty, data),
                System.Net.HttpStatusCode.Accepted => Results.Accepted(string.Empty, data),
                System.Net.HttpStatusCode.NoContent => Results.NoContent(),
                System.Net.HttpStatusCode.BadRequest => Results.BadRequest(data),
                System.Net.HttpStatusCode.Unauthorized => Results.Unauthorized(),
                System.Net.HttpStatusCode.NotFound => Results.NotFound(data),
                System.Net.HttpStatusCode.Conflict => Results.Conflict(data),
                _ => throw new NotImplementedException("Metodo HTTP invalido."),
            };
        }

        public static IResult Send<T>(this Response<T> response, Func<Response<T>, IResult> resultFactory)
            => resultFactory?.Invoke(response);

        public static IResult SendAsProblem<T>(this Response<T> response, string tittle = null, string description = null, string instance = null, string type = null)
        {
            if (response.IsSuccess)
                Results.Ok(response);

            var detail = response.Data is not null && response.Data is string message ? message : description;
            
            var extensions = response.Errors?.Select((e, index) =>
            {
                var splitError = e.Split(':', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                string key = splitError.Length > 1 ? splitError[1] : $"{index}";
                object value = splitError.LastOrDefault();
                return (Key: key, Value: value);
            }).ToDictionary(d => d.Key, d => d.Value);

            return Results.Problem(detail, instance, (int)response.StatusCode, tittle, type, extensions);
        }
        
    }
}
