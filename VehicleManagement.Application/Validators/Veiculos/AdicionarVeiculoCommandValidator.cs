using FluentValidation;
using VehicleManagement.Application.Commands.Veiculos;
using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Application.Validators.Veiculos;

public class AdicionarVeiculoCommandValidator : AbstractValidator<AdicionarVeiculoCommand>
{
    public AdicionarVeiculoCommandValidator()
    {
        RuleFor(command => command.Descricao)
            .NotEmpty().WithMessage("Descricao e obrigatoria.")
            .MaximumLength(100).WithMessage("Descricao deve ter no maximo 100 caracteres.");

        RuleFor(command => command.Marca)
            .Must(marca => Enum.IsDefined(typeof(Marca), marca))
            .WithMessage("Marca deve ser um valor valido.");

        RuleFor(command => command.Modelo)
            .NotEmpty().WithMessage("Modelo e obrigatorio.")
            .MaximumLength(30).WithMessage("Modelo deve ter no maximo 30 caracteres.");

        RuleFor(command => command.Valor)
            .GreaterThanOrEqualTo(0).When(command => command.Valor.HasValue)
            .WithMessage("Valor deve ser maior ou igual a zero.");
    }
}
