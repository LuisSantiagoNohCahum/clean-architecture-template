using Microsoft.AspNetCore.Http;
using System;
namespace Course.Profile.Application.Extensions
{
    public static class ResponseExtensions
    {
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
