using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Course.Profile.API.Common
{
    public class FluentValidatorFilter(IServiceProvider serviceProvider) : IEndpointFilter
    {
        public async ValueTask<object> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            foreach (var arg in context.Arguments)
            {
                var argumentType = Nullable.GetUnderlyingType(arg?.GetType()) ?? arg?.GetType();
                if (argumentType is null)
                    continue;

                var targetValidatorType = typeof(IValidator<>).MakeGenericType(argumentType);
                var validatorInstance = serviceProvider.GetService(targetValidatorType) as IValidator;

                if (validatorInstance is null)
                    continue;

                var validationContext = new ValidationContext<object>(arg);
                var result = await validatorInstance.ValidateAsync(validationContext);

                if (result.IsValid)
                    continue;

                var errors = result.Errors.Select(x => $"{x.PropertyName}: {x.ErrorMessage}").ToArray();
                var response = Domain.Response.Fail("Ocurrio un error al validar la solicitud.", HttpStatusCode.BadRequest, errors);
                var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions() { 
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                return Results.Content(jsonResponse, "application/json", Encoding.UTF8, StatusCodes.Status400BadRequest);
            }

            return await next(context);
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            foreach (var arg in context.ActionArguments)
            {
                var argumentType = arg.Value?.GetType();
                if (argumentType is null) 
                    continue;

                var targetValidatorType = typeof(IValidator<>).MakeGenericType(argumentType);
                var validatorInstance = serviceProvider.GetService(targetValidatorType) as  IValidator;

                if(validatorInstance is null)
                    continue;

                var validationContext = new ValidationContext<object>(arg.Value);
                var result = await validatorInstance.ValidateAsync(validationContext);

                if (result.IsValid)
                    continue;

                var errors = result.Errors.Select(x => $"{x.PropertyName}: {x.ErrorMessage}").ToArray();
                var response = Domain.Response.Fail("Ocurrio un error al validar la solicitud.", HttpStatusCode.BadRequest, errors);
                context.Result = new BadRequestObjectResult(response);
                return;
            }

            await next();
        }
    }
}
