using FluentValidation;
using Core.Dto;

namespace Service.Validacion;

public class ValidadorModelo : AbstractValidator<ModeloDto>
{
    public ValidadorModelo()
    {
        RuleFor(x => x.idFabricante)
            .GreaterThan(0).WithMessage("El idFabricante debe ser mayor que 0");

        RuleFor(x => x.idPaisOrigen)
            .GreaterThan(0).WithMessage("El idPaisOrigen debe ser mayor que 0");

        RuleFor(z => z.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio")
            .MinimumLength(3).WithMessage("El nombre debe tener al menos 3 caracteres.")
            .MaximumLength(45).WithMessage("El nombre no puede tener más de 45 caracteres");
    }
}
