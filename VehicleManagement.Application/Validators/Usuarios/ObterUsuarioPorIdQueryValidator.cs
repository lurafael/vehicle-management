using FluentValidation;
using VehicleManagement.Application.Queries.Usuarios;

namespace VehicleManagement.Application.Validators.Usuarios;

public class ObterUsuarioPorIdQueryValidator : AbstractValidator<ObterUsuarioPorIdQuery>
{
    public ObterUsuarioPorIdQueryValidator()
    {
        RuleFor(query => query.Id)
            .NotEmpty().WithMessage("Id do usuário é obrigatório.");
    }
}
