using Course.Profile.Domain.Requests.User;

namespace Course.Profile.Domain.Validators.User;

public sealed class RegisterValidator: AbstractValidator<RegisterRequest>
{
    public RegisterValidator() 
    {
        RuleFor(x => x.UserName)
            .NotNull()
            .NotEmpty();

        RuleFor(r => r.Email)
            .NotNull()
            .EmailAddress();

        RuleFor(r => r.Password)
            .NotNull()
            .Matches(@"^(?=.*[a-z]){3}(?=.*[A-Z]){3}(?=.*\d){2}(?=.*[\W@$!%*?&]){2}[A-Za-z\d@$!%*?&]{10}$")
            .WithMessage("La contraseña debe contener como minimo 2 numeros, 2 letras minusculas, 2 letras mayusculas y 2 caracteres especiales");
    }
}

