using Course.Profile.Domain.Requests.Auth;

namespace Course.Profile.Domain.Validators.Auth;

public sealed class LoginValidator: AbstractValidator<LoginRequest>
{
    public LoginValidator()
    {
        RuleFor(p => p.Email)
            .NotNull()
            .EmailAddress();

        RuleFor(p => p.Password)
            .NotNull();

    }
}
