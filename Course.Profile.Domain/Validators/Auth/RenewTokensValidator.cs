using Course.Profile.Domain.Requests.Auth;

namespace Course.Profile.Domain.Validators.Auth;

public sealed class RenewTokensValidator: AbstractValidator<RenewTokensRequest>
{
    public RenewTokensValidator() 
    { 
        RuleFor(r => r.RefreshToken)
            .NotNull()
            .NotEmpty()
            .WithMessage("Debe proporcionar un token valido.");
    }
}

