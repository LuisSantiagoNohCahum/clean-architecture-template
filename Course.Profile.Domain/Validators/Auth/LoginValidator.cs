using Course.Profile.Domain.Requests.Auth;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Profile.Domain.Validators.Auth
{
    public class LoginValidator: AbstractValidator<LoginRequest>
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
}
