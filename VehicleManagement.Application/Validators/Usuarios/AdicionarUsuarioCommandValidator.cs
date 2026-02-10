using FluentValidation;
using VehicleManagement.Application.Commands.Usuarios;

namespace VehicleManagement.Application.Validators.Usuarios;

public class AdicionarUsuarioCommandValidator : AbstractValidator<AdicionarUsuarioCommand>
{
    public AdicionarUsuarioCommandValidator()
    {
        RuleFor(command => command.Nome)
            .NotEmpty().WithMessage("Nome e obrigatorio.")
            .MinimumLength(3).WithMessage("Nome deve ter no minimo 3 caracteres.");

        RuleFor(command => command.Login)
            .NotEmpty().WithMessage("Login e obrigatorio.")
            .MinimumLength(3).WithMessage("Login deve ter no minimo 3 caracteres.");

        RuleFor(command => command.Senha)
            .NotEmpty().WithMessage("Senha e obrigatoria.")
            .MinimumLength(6).WithMessage("Senha deve ter no minimo 6 caracteres.");
    }
}
