using FluentValidation;
using VehicleManagement.Application.Queries.Veiculos;

namespace VehicleManagement.Application.Validators.Veiculos;

public class ListarVeiculosQueryValidator : AbstractValidator<ListarVeiculosQuery>
{
    public ListarVeiculosQueryValidator()
    {
        RuleFor(query => query)
            .NotNull().WithMessage("Requisição inválida.");
    }
}
