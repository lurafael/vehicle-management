using FluentValidation;
using VehicleManagement.Application.Queries.Veiculos;

namespace VehicleManagement.Application.Validators.Veiculos;

public class ObterVeiculoPorIdQueryValidator : AbstractValidator<ObterVeiculoPorIdQuery>
{
    public ObterVeiculoPorIdQueryValidator()
    {
        RuleFor(query => query.Id)
            .NotEmpty().WithMessage("Id do veículo é obrigatório.");
    }
}
