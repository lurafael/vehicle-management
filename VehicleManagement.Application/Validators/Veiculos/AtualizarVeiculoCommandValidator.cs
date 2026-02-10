using FluentValidation;
using VehicleManagement.Application.Commands.Veiculos;
using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Application.Validators.Veiculos;

public class AtualizarVeiculoCommandValidator : AbstractValidator<AtualizarVeiculoCommand>
{
    public AtualizarVeiculoCommandValidator()
    {
        RuleFor(command => command.Descricao)
            .NotEmpty().WithMessage("Descrição é obrigatória.")
            .MaximumLength(100).WithMessage("Descrição deve ter no máximo 100 caracteres.");

        RuleFor(command => command.Marca)
            .Must(marca => Enum.IsDefined(typeof(Marca), marca))
            .WithMessage("Marca deve ser um valor válido.");

        RuleFor(command => command.Modelo)
            .NotEmpty().WithMessage("Modelo é obrigatório.")
            .MaximumLength(30).WithMessage("Modelo deve ter no máximo 30 caracteres.");

        RuleFor(command => command.Valor)
            .GreaterThanOrEqualTo(0).When(command => command.Valor.HasValue)
            .WithMessage("Valor deve ser maior ou igual a zero.");
    }
}
