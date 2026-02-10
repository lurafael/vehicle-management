using FluentValidation;
using VehicleManagement.Application.Queries.Auth;

namespace VehicleManagement.Application.Validators.Auth;

public class LoginQueryValidator : AbstractValidator<LoginQuery>
{
    public LoginQueryValidator()
    {
        RuleFor(query => query.Login)
            .NotEmpty().WithMessage("Login é obrigatório.");

        RuleFor(query => query.Senha)
            .NotEmpty().WithMessage("Senha é obrigatória.");
    }
}
