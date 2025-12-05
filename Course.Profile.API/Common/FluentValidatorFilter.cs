using FluentValidation.Results;

namespace Course.Profile.API.Common;

public sealed class FluentValidatorFilter(IServiceProvider serviceProvider) : IEndpointFilter
{
    private const string FailValidationMessage = "Ocurrio un error al validar la solicitud.";

    public async ValueTask<object> InvokeAsync(EndpointFilterInvocationContext context, 
                                               EndpointFilterDelegate next)
    {
        foreach (var arg in context.Arguments)
        {
            (var IsValidator, var result) = await ValidateArgumentAsync(arg);

            if (!IsValidator || result.IsValid)
                continue;

            var errors = result.Errors.Select(x => $"{x.PropertyName}: {x.ErrorMessage}").ToArray();
            var response = Response.Fail(FailValidationMessage, HttpStatusCode.BadRequest, errors);

            var options = new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var jsonResponse = JsonSerializer.Serialize(response, options);

            return Results.Content(jsonResponse, 
                CommonConstants.ApplicationJson, 
                Encoding.UTF8, 
                StatusCodes.Status400BadRequest);
        }

        return await next(context);
    }

    private async Task<(bool IsValidator, ValidationResult Result)> ValidateArgumentAsync(object argument)
    {
        var fallbackType = argument?.GetType();
        var argumentType = Nullable.GetUnderlyingType(fallbackType) ?? fallbackType;

        if (argumentType is null)
        {
            return (false, default);
        }

        var targetValidatorType = typeof(IValidator<>).MakeGenericType(argumentType);
        var validatorInstance = serviceProvider.GetService(targetValidatorType) as IValidator;

        if (validatorInstance is null)
        {
            return (false, default);
        }

        var validationContext = new ValidationContext<object>(argument);
        var validationResult = await validatorInstance.ValidateAsync(validationContext);
        return (true, validationResult);
    }
}

