using FluentValidation;
using VehicleManagement.Application.Commands.Veiculos;

namespace VehicleManagement.Application.Validators.Veiculos;

public class ExcluirVeiculoCommandValidator : AbstractValidator<ExcluirVeiculoCommand>
{
    public ExcluirVeiculoCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty().WithMessage("Id do veículo é obrigatório.");
    }
}
